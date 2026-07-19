using RedeLuz.Application.AuthService;
using RedeLuz.Application.Interfaces;
using RedeLuz.Domain.Users;
using System.Security.Authentication;

namespace RedeLuz.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByUsernameAsync(dto.Username);

        if (user == null || !_passwordHasher.Verify(user.PasswordHash, dto.Password))
        {
            throw new UnauthorizedAccessException("Credenciais inválidas.");
        }

        return _tokenService.GenerateToken(user);
    }
}