using Lab5.Application.Interfaces.Persistence;
using Lab5.Application.Interfaces.Persistence.Repositories;
using Lab5.Infrastructure.Persistence.Config;
using Lab5.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Infrastructure.Persistence;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddInfrastructurePersistence(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        services.AddScoped<IPersistenceContext, PersistenceContext>();

        services.AddSingleton<IAccountRepository, AccountRepository>();
        services.AddSingleton<IAdminSessionRepository, AdminSessionRepository>();
        services.AddSingleton<IUserSessionRepository, UserSessionRepository>();
        services.AddSingleton<IOperationRepository, OperationRepository>();

        services.Configure<PersistenceOptions>(configuration.GetSection("Persistence"));
        return services;
    }
}