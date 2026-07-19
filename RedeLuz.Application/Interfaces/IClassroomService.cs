using RedeLuz.Application.Model.Classrooms;
using RedeLuz.Domain.Classrooms;

namespace RedeLuz.Application.Interfaces;
public interface IClassroomService : IService<Classroom>
{
    Task CreateClassroomAsync(ClassroomDto classroomDto);
    Task<IEnumerable<ClassroomDto>> GetAllClassroomsAsync();
}
