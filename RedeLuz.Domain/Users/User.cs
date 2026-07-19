using RedeLuz.Domain.Common;

namespace RedeLuz.Domain.Users;

public class User : AuditedAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public string Username { get; private set; }
    public string PasswordHash { get; set; } = string.Empty;
    public UserType Type { get; set; }
    public AcademicProfile? AcademicProfile { get; set; }
    public SpecialistProfile? SpecialistProfile { get; set; }

    private User()
    { }

    public User(
        string name, string email, DateTime dataNascimento, string passwordHash, UserType type)

    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email é obrigatório.");
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Senha é obrigatória.");

        Email = email;
        PasswordHash = passwordHash;
        Type = type;
        DataNascimento = dataNascimento;

        Username = GerarUsername(name);
    }

    private static string GerarUsername(string fullName)
    {
        var nomes = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (nomes.Length == 0)
        {
            throw new ArgumentException("O nome completo é obrigatório.");
        }

        if (nomes.Length < 2)
            return nomes.First().ToLower(); // Caso tenha apenas um nome

        return $"{nomes.First()} {nomes.Last()}";
    }
}