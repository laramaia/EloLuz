using RedeLuz.Domain.Quizzes;

namespace RedeLuz.Application.Interfaces;
public interface IQuizzService : IService<Quiz>
{
    Task<bool> ValidateQuizStructureAsync(Guid id);
}