using Domain.Entities;

namespace Domain.Repositories;

public interface IAssetRepository : IRepository<Asset, Guid>
{
    Task<Asset?> GetForUpdateAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken);
    Task<Asset?> GetByIdAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Asset>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<bool> DeleteOwnedAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken);
}
