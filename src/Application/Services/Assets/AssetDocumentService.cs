using Application.Services.Document;
using Domain.Entities;
using Domain.Repositories;
using Shared.CurrentUser;

namespace Application.Services.Assets;

public sealed class AssetDocumentService(
    IAssetRepository assets,
    IDocumentRepository documents,
    IAssetDocumentRepository attachments,
    ICurrentUserService currentUser) : IAssetDocumentService
{
    public async Task<IReadOnlyList<AssetDocumentDto>> ListAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var ownerId = currentUser.UserId;
        await RequireOwnedAssetAsync(assetId, ownerId, cancellationToken);
        var items = await attachments.ListAsync(assetId, ownerId, cancellationToken);
        return items.Select(item => new AssetDocumentDto(
            item.DocumentId, item.Purpose, item.Document.Name, item.Document.FileType,
            item.Document.Size, item.AttachedAtUtc)).ToList();
    }

    public async Task<bool> AttachAsync(
        Guid assetId, AttachAssetDocumentRequest request, CancellationToken cancellationToken)
    {
        var ownerId = currentUser.UserId;
        await RequireOwnedAssetAsync(assetId, ownerId, cancellationToken);
        var document = await documents.GetByIdAsync(request.DocumentId, cancellationToken);
        if (document is null || document.UserId != ownerId || document.DeletedAtUtc is not null)
            throw new KeyNotFoundException("Document not found.");

        if (request.Purpose == AssetDocumentPurpose.Photo)
            PhotoUploadPolicy.ValidateStoredFileType(document.FileType);

        return await attachments.TryAddAsync(
            new AssetDocument(assetId, request.DocumentId, request.Purpose), cancellationToken);
    }

    public async Task<bool> DetachAsync(Guid assetId, Guid documentId, CancellationToken cancellationToken)
    {
        var ownerId = currentUser.UserId;
        await RequireOwnedAssetAsync(assetId, ownerId, cancellationToken);
        return await attachments.RemoveAsync(assetId, documentId, ownerId, cancellationToken);
    }

    private async Task RequireOwnedAssetAsync(Guid assetId, Guid ownerId, CancellationToken cancellationToken)
    {
        if (await assets.GetByIdAsync(assetId, ownerId, cancellationToken) is null)
            throw new KeyNotFoundException("Asset not found.");
    }
}
