using RedeLuz.Domain.Common;

namespace RedeLuz.Domain.Classrooms;
public class Classroom : AuditedAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public Guid? TeacherId { get; set; }
}