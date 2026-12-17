using Domain.Entities;

namespace Application.Services.Assets;

public sealed record AttachAssetDocumentRequest(Guid DocumentId, AssetDocumentPurpose Purpose);

public sealed record AssetDocumentDto(
    Guid DocumentId, AssetDocumentPurpose Purpose, string Name, string FileType, string Size, DateTime AttachedAtUtc);

public interface IAssetDocumentService
{
    Task<IReadOnlyList<AssetDocumentDto>> ListAsync(Guid assetId, CancellationToken cancellationToken);
    Task<bool> AttachAsync(Guid assetId, AttachAssetDocumentRequest request, CancellationToken cancellationToken);
    Task<bool> DetachAsync(Guid assetId, Guid documentId, CancellationToken cancellationToken);
}
