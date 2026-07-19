using RedeLuz.Application.Interfaces;
using RedeLuz.Application.Model.Classrooms;
using RedeLuz.Domain.Classrooms;

namespace RedeLuz.Application.Services;
public class ClassroomService : ServiceBase<Classroom>, IClassroomService
{
    public ClassroomService(IClassroomRepository repository) : base(repository)
    { }
    public async Task CreateClassroomAsync(ClassroomDto dto)
    {
        var classroom = new Classroom
        {
            Name = dto.Name,
            AcademicYear = dto.AcademicYear,
            TeacherId = dto.TeacherId
        };

        await _repository.AddAsync(classroom);
        await _repository.SaveChangesAsync();
    }

    public async Task<IEnumerable<ClassroomDto>> GetAllClassroomsAsync()
    {
        var classrooms = await _repository.GetAllAsync();
        return classrooms.Select(c => new ClassroomDto
        {
            Name = c.Name,
            AcademicYear = c.AcademicYear,
            TeacherId = c.TeacherId
        });
    }
}
