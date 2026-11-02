using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services;

public sealed class DocumentEventService(
    IDocumentEventRepository repository,
    IDocumentRepository documentRepository,
    ISubSectionRepository subSectionRepository) : IDocumentEventService
{
    public async Task<DocumentEventDto> AttachDocumentToEventAsync(
        AttachDocumentToEventRequest request, 
        CancellationToken cancellationToken = default)
    {
        // Verify document exists
        var document = await documentRepository.GetByIdAsync(request.DocumentId, cancellationToken);
        if (document is null)
            throw new InvalidOperationException($"Document with ID {request.DocumentId} not found.");

        string? subSectionName = null;

        if (request.SubSectionId is Guid subSectionId)
        {
            var subSection = await subSectionRepository.GetByIdAsync(
                subSectionId,
                cancellationToken);

            if (subSection is null)
                throw new KeyNotFoundException($"Subsection with ID {subSectionId} was not found.");

            if (subSection.EventId != request.EventId)
                throw new ArgumentException("The subsection does not belong to the specified event.");

            subSectionName = subSection.Name;
        }

        // Create the attachment
        var documentEvent = new EventDocumentsLookup
        {
            Id = Guid.NewGuid(),
            DocumentId = request.DocumentId,
            EventId = request.EventId,
            SubSectionId = request.SubSectionId,
            AttachedAtUtc = DateTime.UtcNow
        };

        var created = await repository.AddAsync(documentEvent, cancellationToken);
        return ToDto(created, document, subSectionName);
    }

    public async Task DetachDocumentFromEventAsync(
        Guid documentId, 
        Guid eventId, 
        CancellationToken cancellationToken = default)
    {
        await repository.DeleteAsync(documentId, eventId, cancellationToken);
    }

    public async Task<IReadOnlyList<DocumentEventDto>> GetDocumentsByEventIdAsync(
        Guid eventId, 
        CancellationToken cancellationToken = default)
    {
        var documentEvents = await repository.GetByEventIdAsync(eventId, cancellationToken);
        return documentEvents
            .Select(de => ToDto(de, de.Document))
            .ToList();
    }

    public async Task<IReadOnlyList<DocumentEventDto>> GetEventsByDocumentIdAsync(
        Guid documentId, 
        CancellationToken cancellationToken = default)
    {
        var documentEvents = await repository.GetByDocumentIdAsync(documentId, cancellationToken);
        return documentEvents
            .Select(de => ToDto(de, de.Document))
            .ToList();
    }

    private static DocumentEventDto ToDto(
        EventDocumentsLookup documentEvent,
        Document? document = null,
        string? subSectionName = null)
    {
        return new DocumentEventDto(
            documentEvent.DocumentId,
            documentEvent.EventId,
            documentEvent.SubSectionId,
            documentEvent.AttachedAtUtc,
            document is not null ? MapToDocumentDto(document) : null,
            documentEvent.Event?.Title,
            subSectionName ?? documentEvent.SubSection?.Name
        );
    }

    private static DocumentDto MapToDocumentDto(Document document)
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
