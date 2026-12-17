using Domain.Entities;

namespace Domain.Repositories;

public interface IAssetDocumentRepository
{
    Task<IReadOnlyList<AssetDocument>> ListAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken);
    Task<bool> TryAddAsync(AssetDocument attachment, CancellationToken cancellationToken);
    Task<bool> RemoveAsync(Guid assetId, Guid documentId, Guid ownerId, CancellationToken cancellationToken);
}
