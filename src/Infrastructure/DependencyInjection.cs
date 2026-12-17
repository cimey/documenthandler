using Domain.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IPendingUploadRepository, PendingUploadRepository>();
        services.AddScoped<ISubSectionRepository, SubSectionRepository>();
        services.AddScoped<IDocumentEventRepository, DocumentEventRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IAssetDocumentRepository, AssetDocumentRepository>();
        services.AddScoped<IEventDocumentLookupsRepository, EventDocumentLookupsRepository>();

        return services;
    }
}

