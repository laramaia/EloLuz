using RedeLuz.Application.Interfaces;
using RedeLuz.Domain.Common;
using RedeLuz.Domain.Common.Interfaces;

namespace RedeLuz.Application.Services;
public class ServiceBase<TEntity> : IService<TEntity>
    where TEntity : AuditedAggregateRoot
{
    protected readonly IRepository<TEntity> _repository;

    public ServiceBase(IRepository<TEntity> repository)
    {
        _repository = repository;
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
        => await _repository.GetAllAsync();

    public virtual async Task<TEntity?> GetByIdAsync(Guid id)
        => await _repository.GetByIdAsync(id);

    public virtual async Task AddAsync(TEntity entity)
    {
        await _repository.AddAsync(entity);
        await _repository.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(TEntity entity)
    {
        _repository.Update(entity);
        await _repository.SaveChangesAsync();
    }

    public virtual async Task RemoveAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity != null)
        {
            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }
    }
}