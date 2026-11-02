using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services;

public sealed class DocumentService(IDocumentRepository repository) : IDocumentService
{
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

    public async Task<DocumentDto> CreateAsync(CreateDocumentRequest request, CancellationToken cancellationToken = default)
    {
        var document = new Document
        {
            Id = Guid.NewGuid(),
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

    private static DocumentDto ToDto(Document document)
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
}

