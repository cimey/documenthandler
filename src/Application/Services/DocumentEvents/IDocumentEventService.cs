using Models.Inputs.DocumentEvent;
using Models.Outputs.EventDocuments;

namespace Application.Services.DocumentEvents;

public interface IDocumentEventService
{
    Task<EventDocumentDto> AttachDocumentToEventAsync(AttachDocumentToEventRequest request, CancellationToken cancellationToken = default);
    Task DetachDocumentFromEventAsync(Guid documentId, Guid eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventDocumentDto>> GetDocumentsByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventDocumentDto>> GetEventsByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
}
