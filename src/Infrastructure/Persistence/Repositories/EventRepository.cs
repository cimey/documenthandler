using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class EventRepository : BaseRepository<Event, Guid>, IEventRepository
{
    public EventRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Event>> GetByAssetIdAsync(
        Guid assetId, Guid userId, CancellationToken cancellationToken)
    {
        return await Entities.AsNoTracking()
            .Where(item => item.AssetId == assetId && item.UserId == userId)
            .OrderByDescending(item => item.EventDate)
            .ThenBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Event?> GetForUpdateAsync(Guid eventId, Guid userId, CancellationToken cancellationToken)
    {
        return Entities.AsTracking()
            .FirstOrDefaultAsync(item => item.Id == eventId && item.UserId == userId, cancellationToken);
    }

    public async Task<Event?> GetByIdAsync(Guid eventId, Guid userId)
    {
        return await Entities
            .AsNoTracking()
            .Include(x => x.SubSections)
            .Include(x => x.DocumentEvents)
                .ThenInclude(x => x.Document)
                    .ThenInclude(x => x.Tags)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == eventId && x.UserId == userId);
    }

    public async Task<IReadOnlyList<Event>> GetByUserIdAsync(Guid userId)
    {
        return await Entities
            .AsNoTracking()
            .Include(x => x.SubSections)
            .Include(x => x.DocumentEvents)
                .ThenInclude(x => x.Document)
                    .ThenInclude(x => x.Tags)
            .AsSplitQuery()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.EventDate)
            .ToListAsync();
    }
}
