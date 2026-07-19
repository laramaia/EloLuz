using RedeLuz.Domain.Quizzes;

namespace RedeLuz.Application.Model.Quizzes;
public class QuizOptionDto
{
    public Guid Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
    public int AttentionLevel { get; set; }
    public string Feedback { get; set; }

    public Guid QuizId { get; set; }

    public Quiz Quizz { get; set; } = null!;
}