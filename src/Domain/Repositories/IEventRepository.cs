using Domain.Entities;

namespace Domain.Repositories;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(Guid eventId, Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Event>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Event entityEvent, CancellationToken cancellationToken = default);

    void Update(Event entityEvent);

    void Delete(Event entityEvent);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
