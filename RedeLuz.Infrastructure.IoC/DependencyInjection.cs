using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedeLuz.Application.Interfaces;
using RedeLuz.Application.Services;
using RedeLuz.Domain.Classrooms;
using RedeLuz.Domain.Quizzes;
using RedeLuz.Domain.Users;         
using RedeLuz.Infrastructure.Repositories;
using RedeLuz.Infrastructure.Services;    

namespace RedeLuz.Infrastructure.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClassroomRepository, ClassroomRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IClassroomService, ClassroomService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IQuizRepository, QuizzRepository>();
        services.AddScoped<IQuizzService, QuizzService>();

        return services;
    }
}