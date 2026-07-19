using RedeLuz.Application.Model.Quizzes;
using System.ComponentModel.DataAnnotations;

namespace RedeLuz.Application.Model.Modules;
public class ModuleDto
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "O subtítulo é obrigatório.")]
    public string Subtitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "A lista de quizzes é obrigatória.")]
    [MinLength(5, ErrorMessage = "O módulo deve conter exatamente 5 quizzes.")]
    [MaxLength(5, ErrorMessage = "O módulo não pode ter mais que 5 quizzes.")]
    public List<QuizDto> Quizzes { get; set; } = new();
}