using Microsoft.Extensions.DependencyInjection;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Infrastructure.Shared.Services;

namespace RealEstate.Infrastructure.Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();
        services.AddScoped<IFileStoragePort, FileStorageService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
