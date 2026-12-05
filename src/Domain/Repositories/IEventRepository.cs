using Domain.Entities;

namespace Domain.Repositories;

public interface IEventRepository : IRepository<Event, Guid>
{
    Task<Event?> GetByIdAsync(Guid eventId, Guid userId);

    Task<IReadOnlyList<Event>> GetByUserIdAsync(Guid userId);
}
