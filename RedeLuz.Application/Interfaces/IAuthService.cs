using RedeLuz.Application.AuthService;

namespace RedeLuz.Application.Interfaces;
public interface IAuthService
{
    Task<string> LoginAsync(LoginDto dto);
}