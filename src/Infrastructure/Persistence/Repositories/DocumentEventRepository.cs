using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class 
    DocumentEventRepository(ApplicationDbContext dbContext) : IDocumentEventRepository
{
    public async Task<EventDocumentsLookup> AddAsync(EventDocumentsLookup documentEvent, CancellationToken cancellationToken = default)
    {
        dbContext.EventDocumentsLookup.Add(documentEvent);
        await dbContext.SaveChangesAsync(cancellationToken);
        return documentEvent;
    }

    public async Task DeleteAsync(Guid documentId, Guid eventId, CancellationToken cancellationToken = default)
    {
        var documentEvent = await GetByDocumentAndEventIdAsync(documentId, eventId, cancellationToken);
        if (documentEvent is not null)
        {
            dbContext.EventDocumentsLookup.Remove(documentEvent);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IReadOnlyList<EventDocumentsLookup>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await dbContext.EventDocumentsLookup
            .AsNoTracking()
            .Include(x => x.Document)
                .ThenInclude(d => d.Tags)
            .Include(x => x.Event)
            .Include(x => x.SubSection)
            .Where(x => x.EventId == eventId)
            .OrderByDescending(x => x.AttachedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EventDocumentsLookup>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        return await dbContext.EventDocumentsLookup
            .AsNoTracking()
            .Include(x => x.Document)
                .ThenInclude(d => d.Tags)
            .Include(x => x.Event)
            .Include(x => x.SubSection)
            .Where(x => x.DocumentId == documentId)
            .OrderByDescending(x => x.AttachedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<EventDocumentsLookup?> GetByDocumentAndEventIdAsync(Guid documentId, Guid eventId, CancellationToken cancellationToken = default)
    {
        return await dbContext.EventDocumentsLookup
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.EventId == eventId, cancellationToken);
    }
}
