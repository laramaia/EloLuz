using Microsoft.AspNetCore.Mvc;
using RedeLuz.Application.Interfaces;
using RedeLuz.Application.Model.Classrooms;
using RedeLuz.Domain.Classrooms;

namespace RedeLuz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassroomController : CrudController<Classroom, ClassroomDto>
{
    public ClassroomController(IClassroomService classroomService)
         : base(classroomService)
    { } 
}