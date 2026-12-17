using Application.Contracts;
using Application.Services.AWS;
using Domain.Entities;
using Domain.Repositories;
using Models.Enums;
using Models.Inputs.Documents;
using Models.Inputs.EventDocuments;
using Models.Outputs.Documents;
using Shared.CurrentUser;
using DocumentEntity = Domain.Entities.Document;

namespace Application.Services.Document;

public sealed class DocumentService(
    IDocumentRepository repository,
    ICurrentUserService currentUser,
    IS3Service s3Service,
    IEventRepository events,
    IPendingUploadRepository pendingUploads,
    IEventDocumentLookupsRepository eventDocumentLookups) : IDocumentService
{
    private static readonly HashSet<string> Categories = new(StringComparer.Ordinal)
    {
        "Contract", "Government", "Insurance", "Finance", "Warranty", "Service", "Other"
    };

    public Task<bool> UpdateCategoryAsync(Guid id, string category, CancellationToken cancellationToken = default)
    {
        if (!Categories.Contains(category))
            throw new ArgumentException("Choose a supported document category.", nameof(category));

        return repository.UpdateCategoryAsync(id, category, cancellationToken);
    }

    public async Task<IReadOnlyList<DocumentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var documents = await repository.GetAllAsync(cancellationToken);
        return documents.Select(ToDto).ToList();
    }

    public async Task<DocumentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await repository.GetByIdAsync(id, cancellationToken);
        return document is null ? null : ToDto(document);
    }

    public async Task<PresignedUploadResponse> StartUploadAsync(
        string fileName, string contentType, Guid? eventId, Guid? subSectionId,
        CancellationToken cancellationToken,
        EventAttachmentPurpose attachmentPurpose = EventAttachmentPurpose.SupportingDocument,
        long? sizeBytes = null)
    {
        if (attachmentPurpose == EventAttachmentPurpose.Photo)
            PhotoUploadPolicy.ValidateUpload(contentType, sizeBytes);

        var userId = currentUser.UserId;
        if (eventId is Guid destinationId)
        {
            var destination = await events.GetByIdAsync(destinationId, userId)
                ?? throw new KeyNotFoundException("Event not found.");
            if (subSectionId is Guid sectionId && !destination.SubSections.Any(section => section.Id == sectionId))
                throw new ArgumentException("The subsection does not belong to the specified event.");
        }
        else if (subSectionId.HasValue)
        {
            throw new ArgumentException("An event is required when a subsection is supplied.");
        }

        var safeFileName = Path.GetFileName(fileName);
        var uploadId = Guid.NewGuid();
        var key = $"documents/{userId:N}/{uploadId:N}/{safeFileName}";
        if (string.IsNullOrWhiteSpace(safeFileName) || key.Length > 500)
            throw new ArgumentException("The file name is invalid or too long.");

        const int uploadLifetimeMinutes = 15;
        var createdAtUtc = DateTime.UtcNow;
        var upload = await s3Service.GetWriteUrl(key, contentType, uploadLifetimeMinutes);

        await pendingUploads.AddAsync(new PendingUpload
        {
            Id = uploadId,
            UserId = userId,
            S3Key = key,
            EventId = eventId,
            SubSectionId = subSectionId,
            CreatedAtUtc = createdAtUtc,
            ExpiresAtUtc = createdAtUtc.AddMinutes(uploadLifetimeMinutes)
        }, cancellationToken);

        return new PresignedUploadResponse(uploadId, upload.UploadUrl, upload.FileUrl, upload.Key);
    }

    public async Task<string?> GetDownloadUrlAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var document = await repository.GetByIdAsync(documentId, cancellationToken);
        if (document is null || !Uri.TryCreate(document.FileUrl, UriKind.Absolute, out var fileUri))
            return null;

        var key = Uri.UnescapeDataString(fileUri.AbsolutePath.TrimStart('/'));
        if (!key.StartsWith($"documents/{currentUser.UserId:N}/", StringComparison.Ordinal))
            return null;

        return await s3Service.GetReadUrl(key);
    }

    public async Task<DocumentDto> CreateAsync(CreateDocumentRequest request, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(request.FileUrl))
        {
            if (!Uri.TryCreate(request.FileUrl, UriKind.Absolute, out var fileUri) ||
                !Uri.UnescapeDataString(fileUri.AbsolutePath).StartsWith(
                    $"/documents/{currentUser.UserId:N}/", StringComparison.Ordinal))
                throw new ArgumentException("The file must belong to the current user's upload folder.");
        }

        var document = new DocumentEntity
        {
            Id = Guid.NewGuid(),
            UserId = currentUser.UserId,
            Name = request.Name,
            Category = request.Category,
            FileType = request.FileType,
            Size = request.Size,
            UploadedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = request.ExpiresAtUtc,
            ReferenceNumber = request.ReferenceNumber,
            Notes = request.Notes,
            FileUrl = request.FileUrl,
            Tags = request.Tags?.Select(tag => new DocumentTag
            {
                Id = Guid.NewGuid(),
                Tag = tag,
                CreatedAtUtc = DateTime.UtcNow
            }).ToList() ?? new List<DocumentTag>()
        };

        var created = await repository.AddAsync(document, cancellationToken);
        return ToDto(created);
    }

    private static DocumentDto ToDto(DocumentEntity document)
    {
        return new DocumentDto(
            document.Id,
            document.UserId,
            document.Name,
            document.Category,
            document.FileType,
            document.Size,
            document.UploadedAtUtc,
            document.ExpiresAtUtc,
            document.ReferenceNumber,
            document.Notes,
            document.FileUrl,
            document.Tags.Select(t => t.Tag)
        );
    }

    public async Task<bool> DetachDocumentFromEventAsync(DetachDocumentFromEventRequest request)
    {
        return await eventDocumentLookups.DetachDocumentFromEvent(request);
    }
}

