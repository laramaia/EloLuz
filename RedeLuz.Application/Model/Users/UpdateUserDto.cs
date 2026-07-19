using RedeLuz.Domain.Users;
using System.ComponentModel.DataAnnotations;

namespace RedeLuz.Application.Model.Users;
public class UpdateUserDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public DateTime DataNascimento { get; set; }
    public UserType? Type { get; set; }
    public string? InstitutionalCode { get; set; }
    public string? Grade { get; set; }
    public string? Classroom { get; set; }
    public string? LicenseNumber { get; set; }
    public string? CouncilAcronym { get; set; }
    public string? CouncilState { get; set; }
}