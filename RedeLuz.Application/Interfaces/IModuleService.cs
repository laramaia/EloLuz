using RedeLuz.Application.Model.Quizzes;
using RedeLuz.Domain.Modules;

namespace RedeLuz.Application.Interfaces;
public interface IModuleService : IService<Module>
{
    /// <summary>
    /// Busca todos os usuários cadastrados no sistema.
    /// </summary>
    /// <returns>Uma lista de DTOs contendo as informações básicas de todos os usuários.</returns>
    Task<IEnumerable<QuizDto>> GetAllQuizzesAsync(Guid id);
}
