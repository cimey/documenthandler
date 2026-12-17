using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Shared.CurrentUser;

namespace Infrastructure.Persistence.Repositories;

public sealed class DocumentRepository(ApplicationDbContext dbContext, ICurrentUserService currentUser) : IDocumentRepository
{
    public async Task<IReadOnlyList<Document>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Documents
            .Where(x => x.UserId == currentUser.UserId)
            .AsNoTracking()
            .Include(x => x.Tags)
            .OrderByDescending(x => x.UploadedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Documents
            .AsNoTracking()
            .Include(x => x.Tags)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == currentUser.UserId, cancellationToken);
    }

    public async Task<bool> UpdateCategoryAsync(Guid id, string category, CancellationToken cancellationToken = default)
    {
        return await dbContext.Documents
            .Where(document => document.Id == id && document.UserId == currentUser.UserId &&
                document.DeletedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(document => document.Category, category), cancellationToken) > 0;
    }

    public async Task<Document> AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        dbContext.Documents.Add(document);
        await dbContext.SaveChangesAsync(cancellationToken);
        return document;
    }
}


