using Application.Contracts;

namespace Application.Interfaces;

public interface IDocumentEventService
{
    Task<DocumentEventDto> AttachDocumentToEventAsync(AttachDocumentToEventRequest request, CancellationToken cancellationToken = default);
    Task DetachDocumentFromEventAsync(Guid documentId, Guid eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DocumentEventDto>> GetDocumentsByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DocumentEventDto>> GetEventsByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
}
