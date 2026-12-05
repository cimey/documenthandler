using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories
{
    public abstract class BaseRepository<TEntity, TId> where TEntity : BaseEntity<TId>
    {
        private readonly DbContext _context;

        protected BaseRepository(DbContext context)
        {
            _context = context;
        }

        protected DbSet<TEntity> Entities => _context.Set<TEntity>();

        public async Task AddAsync(TEntity entity)
        {
            Entities.Add(entity);
        }

        public Task UpdateAsync(TEntity entity)
        {
            Entities.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(TEntity entity)
        {
            Entities.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<TEntity?> GetByIdAsyn(TId id)
        {
            return await Entities.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            return _context.Database.CommitTransactionAsync(cancellationToken);
        }

        public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            return _context.Database.RollbackTransactionAsync(cancellationToken);
        }

        public IDbContextTransaction? CurrentTransaction => _context.Database.CurrentTransaction;
    }
}
