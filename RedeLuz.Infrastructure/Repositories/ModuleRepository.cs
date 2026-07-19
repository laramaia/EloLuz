using Microsoft.EntityFrameworkCore;
using RedeLuz.Domain.Modules;
using RedeLuz.Infrastructure.Data;

namespace RedeLuz.Infrastructure.Repositories;
public class ModuleRepository : RepositoryBase<Module>, IModuleRepository
{
    public ModuleRepository(AppDbContext db) : base(db)
    { }
    public async Task<Module?> GetByIdWithQuizzesAsync(Guid id)
    {
        return await _dbSet
            .Include(m => m.Quizzes)
        .FirstOrDefaultAsync(m => m.Id == id); 
    }
}