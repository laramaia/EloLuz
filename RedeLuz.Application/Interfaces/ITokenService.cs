using RedeLuz.Domain.Users;

namespace RedeLuz.Application.Interfaces;
public interface ITokenService
{
    string GenerateToken(User user);
}