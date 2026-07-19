using RedeLuz.Domain.Common.Interfaces;

namespace RedeLuz.Domain.Modules;
public interface IModuleRepository : IRepository<Module>
{
    Task<Module?> GetByIdWithQuizzesAsync(Guid id);
}