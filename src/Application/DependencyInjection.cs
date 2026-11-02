using Amazon.Extensions.NETCore.Setup;
using Amazon.S3;
using Application.Interfaces;
using Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<IS3Service, AWSS3Service>();
        services.AddScoped<IDocumentEventService, DocumentEventService>();
        services.AddScoped<IUserProvisioningService, UserProvisioningService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEventService, EventService>();

        services.AddDefaultAWSOptions(configuration.GetAWSOptions("AWS"));
        services.AddAWSService<IAmazonS3>();

        return services;
    }
}

