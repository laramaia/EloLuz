using RedeLuz.Domain.Classrooms;
using RedeLuz.Infrastructure.Data;

namespace RedeLuz.Infrastructure.Repositories;
public class ClassroomRepository : RepositoryBase<Classroom>, IClassroomRepository
{
    public ClassroomRepository(AppDbContext db) : base(db)
    { }
}