using Microsoft.AspNetCore.Mvc;
using RedeLuz.Application.AuthService;
using RedeLuz.Application.Interfaces;

namespace RedeLuz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var token = await _authService.LoginAsync(loginDto);
            return Ok(new{token}); // Devolve o token para o usuário
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized("Usuário ou senha inválidos.");
        }
    }
}