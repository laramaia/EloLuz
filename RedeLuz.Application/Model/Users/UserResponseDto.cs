using RedeLuz.Domain.Users;

namespace RedeLuz.Application.Model.Users;
public class UserResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public UserType Type { get; set; }
    public string? InstitutionalCode { get; set; }
    public string? Grade { get; set; }
    public string? Classroom { get; set; }
    public string? LicenseNumber { get; set; }
    public string? CouncilAcronym { get; set; }
    public string? CouncilState { get; set; }
}