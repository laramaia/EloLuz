using RedeLuz.Application.Interfaces; 
using RedeLuz.Application.Model.Users;
using RedeLuz.Domain.Users;

namespace RedeLuz.Application.Services;

public class UserService : ServiceBase<User>, IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        : base(userRepository)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponseDto> RegisterUserAsync(CreateUserDto dto)
    {
        string primeiroNome = dto.Name.Split(' ').First().ToLower();
        string mesNascimento = dto.DataNascimento.ToString("MM");
        string anoNascimento = dto.DataNascimento.ToString("yyyy");

        string rawPassword = $"{mesNascimento}{primeiroNome}{anoNascimento}";

        var user = new User(
            dto.Name,
            dto.Email,
            dto.DataNascimento,
            _passwordHasher.Hash(rawPassword),
            dto.Type);

        if (dto.Type == UserType.Student)
        {
            user.AcademicProfile = new StudentProfile(dto.InstitutionalCode!, dto.Grade!, dto.Classroom!);
        }
        else if (dto.Type == UserType.Teacher)
        {
            user.AcademicProfile = new AcademicProfile(dto.InstitutionalCode!);
        }
        else if (dto.Type == UserType.Specialist)
        {
            user.SpecialistProfile = new SpecialistProfile(dto.LicenseNumber!, dto.CouncilAcronym!, dto.CouncilState!);
        }

        await AddAsync(user);

        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Username = user.Username,
            Email = user.Email,
            Type = user.Type
        };
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await GetAllAsync();

        return users.Select(u => {
            var student = u.AcademicProfile as StudentProfile;

            return new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                DataNascimento = u.DataNascimento,
                Username = u.Username,
                Email = u.Email,
                Type = u.Type,

                InstitutionalCode = u.AcademicProfile?.InstitutionalCode,

                Grade = student?.Grade,
                Classroom = student?.ClassroomName,

                LicenseNumber = u.SpecialistProfile?.LicenseNumber,
                CouncilAcronym = u.SpecialistProfile?.CouncilAcronym,
                CouncilState = u.SpecialistProfile?.CouncilState
            };
        });
    }
}