using RedeLuz.Domain.Classrooms;
using RedeLuz.Domain.Common;

namespace RedeLuz.Domain.Users;
public class AcademicProfile : Entity
{
    public string InstitutionalCode { get; set; } = string.Empty;
    private readonly List<Classroom> _classrooms = new();
    public IReadOnlyCollection<Classroom> Classrooms => _classrooms.AsReadOnly();

    public AcademicProfile(string institutionalCode)
        => InstitutionalCode = institutionalCode;

    public void AddClassroom(Classroom classroom)
    {
        if (classroom == null) throw new ArgumentNullException(nameof(classroom));

        if (!_classrooms.Any(c => c.Id == classroom.Id))
        {
            _classrooms.Add(classroom);
        }
    }

    public void RemoveClassroom(Guid classroomId)
    {
        var classroom = _classrooms.FirstOrDefault(c => c.Id == classroomId);
        if (classroom != null)
        {
            _classrooms.Remove(classroom);
        }
    }
}

public class StudentProfile : AcademicProfile
{
    public string Grade { get; set; }
    public string ClassroomName { get; set; }

    public StudentProfile(string code, string grade, string classroom) : base(code)
    {
        Grade = grade;
        ClassroomName = classroom;
    }
}