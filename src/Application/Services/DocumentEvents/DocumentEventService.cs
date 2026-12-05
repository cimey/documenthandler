using Domain.Entities;
using Domain.Repositories;
using Models.Inputs.DocumentEvent;
using Models.Outputs.Documents;
using Models.Outputs.EventDocuments;
using Shared.CurrentUser;
using DocumentEntity = Domain.Entities.Document;
namespace Application.Services.DocumentEvents;

public sealed class DocumentEventService(
    IDocumentEventRepository repository,
    IDocumentRepository documentRepository,
    ISubSectionRepository subSectionRepository,
    IEventRepository eventRepository,
    ICurrentUserService currentUser) : IDocumentEventService
{
    public async Task<EventDocumentDto> AttachDocumentToEventAsync(
        AttachDocumentToEventRequest request, 
        CancellationToken cancellationToken = default)
    {
        await RequireOwnedEventAsync(request.EventId, cancellationToken);
        // Repository lookups are scoped to the current document owner.
        var document = await documentRepository.GetByIdAsync(request.DocumentId, cancellationToken);

        if (document is null)
            throw new KeyNotFoundException("Document not found.");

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
            AttachedAtUtc = DateTime.UtcNow,
            EventAttachmentPurpose = request.AttachmentPurpose
        };

        var created = await repository.AddAsync(documentEvent, cancellationToken);
        return ToDto(created, document, subSectionName);
    }

    public async Task DetachDocumentFromEventAsync(
        Guid documentId, 
        Guid eventId, 
        CancellationToken cancellationToken = default)
    {
        await RequireOwnedEventAsync(eventId, cancellationToken);
        await RequireOwnedDocumentAsync(documentId, cancellationToken);
        await repository.DeleteAsync(documentId, eventId, cancellationToken);
    }

    public async Task<IReadOnlyList<EventDocumentDto>> GetDocumentsByEventIdAsync(
        Guid eventId, 
        CancellationToken cancellationToken = default)
    {
        await RequireOwnedEventAsync(eventId, cancellationToken);
        var documentEvents = await repository.GetByEventIdAsync(eventId, cancellationToken);
        return documentEvents
            .Where(de => de.Document.UserId == currentUser.UserId)
            .Select(de => ToDto(de, de.Document))
            .ToList();
    }

    public async Task<IReadOnlyList<EventDocumentDto>> GetEventsByDocumentIdAsync(
        Guid documentId, 
        CancellationToken cancellationToken = default)
    {
        await RequireOwnedDocumentAsync(documentId, cancellationToken);
        var documentEvents = await repository.GetByDocumentIdAsync(documentId, cancellationToken);
        return documentEvents

            .Where(de => de.Event.UserId == currentUser.UserId)
            .Select(de => ToDto(de, de.Document))
            .ToList();
    }

    private async Task RequireOwnedEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        if (await eventRepository.GetByIdAsync(eventId, currentUser.UserId) is null)
            throw new KeyNotFoundException("Event not found.");
    }

    private async Task RequireOwnedDocumentAsync(Guid documentId, CancellationToken cancellationToken)
    {
        if (await documentRepository.GetByIdAsync(documentId, cancellationToken) is null)
            throw new KeyNotFoundException("Document not found.");
    }

    private static EventDocumentDto ToDto(
        EventDocumentsLookup documentEvent,
        DocumentEntity? document = null,
        string? subSectionName = null)
    {
        return new EventDocumentDto(
            documentEvent.DocumentId,
            documentEvent.EventId,
            documentEvent.SubSectionId,
            documentEvent.AttachedAtUtc,
            document is not null ? MapToDocumentDto(document) : null,
            documentEvent.Event?.Title,
            subSectionName ?? documentEvent.SubSection?.Name,
            documentEvent.EventAttachmentPurpose
        );
    }

    private static DocumentDto MapToDocumentDto(DocumentEntity document)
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
