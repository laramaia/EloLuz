using RedeLuz.Domain.Common;

namespace RedeLuz.Domain.Quizzes;
public class QuizOption
{
    public Guid Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public int AttentionLevel { get; set; }
    public string Feedback { get; set; } = string.Empty;

    public Guid QuizId { get; set; }

    public Quiz Quiz { get; set; } = null!;
}
