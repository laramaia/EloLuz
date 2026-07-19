using RedeLuz.Domain.Common;
using RedeLuz.Domain.Quizzes;

namespace RedeLuz.Domain.Modules;
public class Module : AuditedAggregateRoot
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public IReadOnlyCollection<Quiz> Quizzes { get; set; } = Array.Empty<Quiz>();

    private Module() { }

    public Module(string title, string subtitle, List<Quiz> quizzes)
    {
        if (quizzes == null || quizzes.Count != 5)
            throw new ArgumentException("O módulo deve conter exatamente 5 quizzes.");

        Title = title;
        Subtitle = subtitle;
        Quizzes = quizzes;
    }
}