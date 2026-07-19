using Microsoft.AspNetCore.Mvc;
using RedeLuz.Application.Interfaces;
using RedeLuz.Application.Model.Quizzes;
using RedeLuz.Domain.Quizzes;

namespace RedeLuz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizzController : CrudController<Quiz, QuizDto>
{
    public QuizzController(IQuizzService quizzService)
        : base(quizzService)
    { }
}