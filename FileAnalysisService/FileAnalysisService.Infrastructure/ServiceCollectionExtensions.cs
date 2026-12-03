using FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;
using FileAnalysisService.Infrastructure.Repositories;
using FileAnalysisService.UseCases.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace FileAnalysisService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddOptions<FileStoringServiceOptions>().BindConfiguration("FileStoringService");

        services.AddRefitClient<IFileStoringServiceApi>().ConfigureHttpClient((serviceProvider, client) =>
        {
            var clientOptions = serviceProvider.GetRequiredService<IOptions<FileStoringServiceOptions>>();

            client.BaseAddress = new Uri(clientOptions.Value.BaseUrl);
        });

        services.AddScoped<IArtifactProvider, FileStoringServiceClient>();

        services.AddOptions<BuildReportStorageOptions>().BindConfiguration("BuildReportStorage");

        services.AddScoped<IBuildReportRepository, BuildReportRepository>();

        return services;
    }
}
