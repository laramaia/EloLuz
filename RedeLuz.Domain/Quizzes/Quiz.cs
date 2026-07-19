using RedeLuz.Domain.Common;

namespace RedeLuz.Domain.Quizzes;
public class Quiz : AuditedAggregateRoot
{
    public string Title { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string? QuestionMediaUrl { get; set; }
    public List<QuizOption> Options { get; set; } = new();

    private Quiz() { }

    public Quiz(string title, string question, string? questionMediaUrl, List<QuizOption> options)
    {
        if (options == null || options.Count != 4)
            throw new ArgumentException("O quiz deve ter 4 opções.");

        Title = title;
        Question = question;
        QuestionMediaUrl = questionMediaUrl;
        Options = options;
    }
}