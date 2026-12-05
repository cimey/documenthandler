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
