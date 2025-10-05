using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Infrastructure.Mongo.Persistence;
using RealEstate.Infrastructure.Mongo.Persistence.Repositories;

namespace RealEstate.Infrastructure.Mongo;

public static class DependencyInjection
{
    public static IServiceCollection AddMongoInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDb")
            ?? throw new InvalidOperationException("MongoDb connection string is not configured");

        services.AddDbContext<RealEstateDbContext>(options =>
            options.UseMongoDB(connectionString, "RealEstateDb"));

        // Register repositories - CQRS pattern (Read/Write separation)
        
        // Property repositories
        services.AddScoped<IPropertyReadRepository, PropertyReadRepository>();
        services.AddScoped<IPropertyWriteRepository, PropertyWriteRepository>();
        
        // Owner repositories
        services.AddScoped<IOwnerReadRepository, OwnerReadRepository>();
        services.AddScoped<IOwnerWriteRepository, OwnerWriteRepository>();
        services.AddScoped<IOwnerRepository, OwnerRepository>(); // Legacy - for backward compatibility
        
        // PropertyImage repositories
        services.AddScoped<IPropertyImageReadRepository, PropertyImageReadRepository>();
        services.AddScoped<IPropertyImageWriteRepository, PropertyImageWriteRepository>();
        services.AddScoped<IPropertyImageRepository, PropertyImageRepository>(); // Legacy - for backward compatibility
        
        // PropertyTrace repositories
        services.AddScoped<IPropertyTraceReadRepository, PropertyTraceReadRepository>();
        services.AddScoped<IPropertyTraceWriteRepository, PropertyTraceWriteRepository>();
        services.AddScoped<IPropertyTraceRepository, PropertyTraceRepository>(); // Legacy - for backward compatibility
        
        // User repositories
        services.AddScoped<IUserReadRepository, UserRepository>();
        services.AddScoped<IUserWriteRepository, UserRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        
        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
