using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Persistence.Repositories;

public sealed class AssetDocumentRepository(ApplicationDbContext dbContext) : IAssetDocumentRepository
{
    public async Task<IReadOnlyList<AssetDocument>> ListAsync(
        Guid assetId, Guid ownerId, CancellationToken cancellationToken)
    {
        return await OwnedAttachments(assetId, ownerId)
            .AsNoTracking()
            .Include(attachment => attachment.Document)
            .OrderByDescending(attachment => attachment.AttachedAtUtc)
            .ThenBy(attachment => attachment.DocumentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> TryAddAsync(AssetDocument attachment, CancellationToken cancellationToken)
    {
        dbContext.AssetDocuments.Add(attachment);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "pk_asset_documents" })
        {
            dbContext.Entry(attachment).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<bool> RemoveAsync(
        Guid assetId, Guid documentId, Guid ownerId, CancellationToken cancellationToken)
    {
        return await OwnedAttachments(assetId, ownerId)
            .Where(attachment => attachment.DocumentId == documentId)
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }

    private IQueryable<AssetDocument> OwnedAttachments(Guid assetId, Guid ownerId)
    {
        return dbContext.AssetDocuments.Where(attachment =>
            attachment.AssetId == assetId && attachment.Asset.OwnerId == ownerId &&
            attachment.Document.UserId == ownerId && attachment.Document.DeletedAtUtc == null);
    }
}
