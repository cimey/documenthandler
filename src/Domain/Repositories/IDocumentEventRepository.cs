using Domain.Entities;
 

namespace Domain.Repositories;

public interface IDocumentEventRepository
{
    Task<EventDocumentsLookup> AddAsync(EventDocumentsLookup documentEvent, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid documentId, Guid eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventDocumentsLookup>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventDocumentsLookup>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task<EventDocumentsLookup?> GetByDocumentAndEventIdAsync(Guid documentId, Guid eventId, CancellationToken cancellationToken = default);
}
