using Microsoft.EntityFrameworkCore;
using RedeLuz.Domain.Quizzes;
using RedeLuz.Infrastructure.Data;

namespace RedeLuz.Infrastructure.Repositories;
public class QuizzRepository : RepositoryBase<Quiz>, IQuizRepository
{
    public QuizzRepository(AppDbContext db) : base(db)
    { }

    public override async Task<IEnumerable<Quiz>> GetAllAsync()
    {
        return await _dbSet.Include(q => q.Options).ToListAsync();
    }

    public override async Task<Quiz?> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id);
    }
}