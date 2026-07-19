namespace RedeLuz.Application.Model.Quizzes;

public class QuizDto
{
    public Guid? Id { get; set; } 
    public string Title { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string? QuestionMediaUrl { get; set; }
    public List<QuizOptionDto> Options { get; set; } = new();
}