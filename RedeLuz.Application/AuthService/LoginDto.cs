using System.ComponentModel.DataAnnotations;

namespace RedeLuz.Application.AuthService;
public class LoginDto
{
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Password { get; set; } = string.Empty;
}