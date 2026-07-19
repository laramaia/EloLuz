using RedeLuz.Application.Model.Users;
using RedeLuz.Domain.Users;

namespace RedeLuz.Application.Interfaces;
public interface IUserService : IService<User>
{
    /// <summary>
    /// Registra um novo usuário no sistema.
    /// </summary>
    /// <param name="dto">Dados do usuário enviados pelo Admin.</param>
    Task<UserResponseDto> RegisterUserAsync(CreateUserDto dto);

    /// <summary>
    /// Busca todos os usuários cadastrados no sistema.
    /// </summary>
    /// <returns>Uma lista de DTOs contendo as informações básicas de todos os usuários.</returns>
    Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();

    /// <summary>
    /// Remove um usuário do sistema pelo seu identificador único.
    /// </summary>
    /// <param name="id">O GUID que identifica unicamente o usuário a ser deletado.</param>
    /// <exception cref="Exception">Lançada caso o usuário não seja encontrado.</exception>
}
