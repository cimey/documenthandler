using Domain.Entities;

namespace Domain.Repositories
{
    public interface IRepository<TEntity, TId> where TEntity : BaseEntity where TId : notnull
    {
        Task AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(TEntity entity);
        Task SaveChangesAsync();
    }
}
