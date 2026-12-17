using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class AssetRepository(ApplicationDbContext dbContext)
    : BaseRepository<Asset, Guid>(dbContext), IAssetRepository
{
    public Task<Asset?> GetForUpdateAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken)
    {
        return OwnedAssets(ownerId).AsTracking().FirstOrDefaultAsync(asset => asset.Id == assetId, cancellationToken);
    }

    public Task<Asset?> GetByIdAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken = default)
    {
        return OwnedAssets(ownerId).FirstOrDefaultAsync(asset => asset.Id == assetId, cancellationToken);
    }

    public async Task<IReadOnlyList<Asset>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await OwnedAssets(ownerId)
            .OrderBy(asset => asset.Name)
            .ThenBy(asset => asset.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteOwnedAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken)
    {
        return await Entities.Where(asset => asset.Id == assetId && asset.OwnerId == ownerId)
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }

    private IQueryable<Asset> OwnedAssets(Guid ownerId)
    {
        return Entities
            .AsNoTracking()
            .Where(asset => asset.OwnerId == ownerId)
            .Include(asset => asset.PropertyDetails)
            .Include(asset => asset.VehicleDetails);
    }
}
