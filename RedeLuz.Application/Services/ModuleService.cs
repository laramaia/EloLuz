using RedeLuz.Application.Interfaces;
using RedeLuz.Application.Model.Quizzes;
using RedeLuz.Domain.Modules;
using RedeLuz.Domain.Quizzes;
using System.Reflection;

namespace RedeLuz.Application.Services;
public class ModuleService : ServiceBase<Domain.Modules.Module>, IModuleService
{
    private readonly IModuleRepository _moduleRepository;
    public ModuleService(IModuleRepository repository) : base(repository)
    {
        _moduleRepository = repository;
    }

    public async Task<IEnumerable<QuizDto>> GetAllQuizzesAsync(Guid moduleId)
    {
        var module = await _moduleRepository.GetByIdWithQuizzesAsync(moduleId);

        if (module == null)
            throw new Exception("Módulo não encontrado.");

        var quizzesDto = module.Quizzes.Select(quiz => new QuizDto
        {
            Id = quiz.Id,
            Title = quiz.Title,
            Question = quiz.Question,
            QuestionMediaUrl = quiz.QuestionMediaUrl,

            // Mapeia lista interna de opções
            Options = quiz.Options.Select(option => new QuizOptionDto
            {
                Id = option.Id,
                Text = option.Text,
                AttentionLevel = option.AttentionLevel,
                Feedback = option.Feedback
            }).ToList()
        });

        return quizzesDto;
    }
}