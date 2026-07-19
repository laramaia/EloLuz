using RedeLuz.Domain.Common;

namespace RedeLuz.Domain.Common.Interfaces;
public interface IRepository<TEntity>
    where TEntity: AuditedAggregateRoot
{
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(Guid id);
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<bool> SaveChangesAsync();
}