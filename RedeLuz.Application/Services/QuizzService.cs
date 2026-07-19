using RedeLuz.Application.Interfaces;
using RedeLuz.Domain.Quizzes;

namespace RedeLuz.Application.Services;
public class QuizzService : ServiceBase<Quiz>, IQuizzService
{
    public QuizzService(IQuizRepository repository) : base(repository)
    { }

    public async Task<bool> ValidateQuizStructureAsync(Guid id)
    {
        var quizz = await GetByIdAsync(id);
        return quizz != null && ValidarRegras(quizz);
    }

    public override async Task AddAsync(Quiz entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        if (!ValidarRegras(entity))
        {
            throw new Exception("Quizz inválido: Deve ter título, exatamente 4 opções e apenas uma resposta correta.");
        }

        await base.AddAsync(entity);
    }

    private bool ValidarRegras(Quiz quizz)
    {
        return !string.IsNullOrWhiteSpace(quizz.Title) &&
               quizz.Options?.Count == 4;
    }
}