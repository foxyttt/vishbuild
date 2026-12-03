using FileStoringService.Infrastructure.Repositories;
using FileStoringService.UseCases.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ArtifactStorageOptions>(configuration.GetSection("ArtifactStorage"));

        services.AddScoped<IArtifactRepository, ArtifactRepository>();

        return services;
    }
}
