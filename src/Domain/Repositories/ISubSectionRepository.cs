using Domain.Entities;

namespace Domain.Repositories;

public interface ISubSectionRepository
{
    Task<SubSection?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
