using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class EventRepository : IEventRepository
{
    private readonly ApplicationDbContext _context;

    public EventRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Event?> GetByIdAsync(
        Guid eventId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Include(x => x.SubSections)
            .FirstOrDefaultAsync(x => x.Id == eventId && x.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<Event>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .AsNoTracking()
            .Include(x => x.SubSections)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.EventDate)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Event entityEvent, CancellationToken cancellationToken = default)
    {
        await _context.Events.AddAsync(entityEvent, cancellationToken);
    }

    public void Update(Event entityEvent)
    {
        _context.Events.Update(entityEvent);
    }

    public void Delete(Event entityEvent)
    {
        _context.Events.Remove(entityEvent);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
