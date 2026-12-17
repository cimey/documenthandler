using Domain.Entities;

namespace Domain.Repositories;

public interface IEventRepository : IRepository<Event, Guid>
{
    Task<Event?> GetByIdAsync(Guid eventId, Guid userId);

    Task<Event?> GetForUpdateAsync(Guid eventId, Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Event>> GetByUserIdAsync(Guid userId);

    Task<IReadOnlyList<Event>> GetByAssetIdAsync(Guid assetId, Guid userId, CancellationToken cancellationToken);
}
