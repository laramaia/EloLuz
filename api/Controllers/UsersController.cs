using Microsoft.AspNetCore.Mvc;
using RedeLuz.Application.Interfaces;
using RedeLuz.Application.Model.Users;
using RedeLuz.Domain.Users;

namespace RedeLuz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : CrudController<User, UpdateUserDto>
{
    public UsersController(IUserService userService)
        : base(userService)
    { }
}
