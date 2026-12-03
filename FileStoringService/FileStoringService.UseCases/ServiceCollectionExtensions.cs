using FileStoringService.UseCases.SaveArtifact;
using FileStoringService.UseCases.GetArtifact;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ISaveArtifactRequestHandler, SaveArtifactRequestHandler>();
        services.AddScoped<IGetArtifactRequestHandler, GetArtifactRequestHandler>();

        return services;
    }
}
