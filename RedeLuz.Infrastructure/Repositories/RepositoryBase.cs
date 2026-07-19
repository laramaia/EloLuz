using Microsoft.EntityFrameworkCore;
using RedeLuz.Domain.Common;
using RedeLuz.Domain.Common.Interfaces;
using RedeLuz.Infrastructure.Data;

namespace RedeLuz.Infrastructure.Repositories;
public abstract class RepositoryBase<TEntity> : IRepository<TEntity> 
    where TEntity : AuditedAggregateRoot
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<TEntity> _dbSet;

    protected RepositoryBase(AppDbContext db)
    {
        _db = db;
        _dbSet = _db.Set<TEntity>();
    }

    public async virtual Task<IEnumerable<TEntity>> GetAllAsync() => await _dbSet.ToListAsync();
    public async virtual Task<TEntity?> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id);
    public async Task AddAsync(TEntity entity) => await _dbSet.AddAsync(entity);
    public void Update(TEntity entity) => _dbSet.Update(entity);
    public void Remove(TEntity entity) => _dbSet.Remove(entity);
    public async Task<bool> SaveChangesAsync() => await _db.SaveChangesAsync() > 0;
}