using Amazon.S3;
using Application.Services.Assets;
using Application.Services.AWS;
using Application.Services.Document;
using Application.Services.DocumentEvents;
using Application.Services.Event;
using Application.Services.Users;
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
        services.AddScoped<IAssetService, AssetService>();
        services.AddScoped<IAssetDocumentService, AssetDocumentService>();

        services.AddSingleton<IAmazonS3>(sp =>
        {
            var awsKey = configuration["AWS:AccessKey"] ?? throw new InvalidOperationException("AWS Access Key is not configured");
            var awsSecret = configuration["AWS:SecretKey"] ?? throw new InvalidOperationException("AWS Secret Key is not configured");
            var awsRegion = configuration["AWS:Region"] ?? throw new InvalidOperationException("AWS Region is not configured");

            return new AmazonS3Client(awsKey, awsSecret, Amazon.RegionEndpoint.GetBySystemName(awsRegion));
        });

        return services;
    }
}

