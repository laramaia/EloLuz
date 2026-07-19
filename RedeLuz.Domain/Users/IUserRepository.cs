using RedeLuz.Domain.Common.Interfaces;

namespace RedeLuz.Domain.Users;
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByNameAsync(string name);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUsernameAsync(string username);
}