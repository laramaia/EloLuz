using RedeLuz.Domain.Common;

namespace RedeLuz.Application.Interfaces;
public interface IService<TEntity> where TEntity : AuditedAggregateRoot
{
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(Guid id);
    Task AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task RemoveAsync(Guid id);
}