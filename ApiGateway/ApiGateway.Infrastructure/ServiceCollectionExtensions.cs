using ApiGateway.Infrastructure.ExternalServices.FileAnalysisService;
using ApiGateway.Infrastructure.ExternalServices.FileStoringService;
using ApiGateway.Infrastructure.Options;
using ApiGateway.Infrastructure.Repositories;
using ApiGateway.UseCases.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace ApiGateway.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddOptions<SubmissionStorageOptions>().BindConfiguration("SubmissionStorage");
        services.AddOptions<FileStoringServiceOptions>().BindConfiguration("FileStoringService");
        services.AddOptions<FileAnalysisServiceOptions>().BindConfiguration("FileAnalysisService");

        services.AddRefitClient<IFileStoringServiceApi>().ConfigureHttpClient((serviceProvider, client) =>
        {
            var clientOptions = serviceProvider.GetRequiredService<IOptions<FileStoringServiceOptions>>();

            client.BaseAddress = new Uri(clientOptions.Value.BaseUrl);
        });

        services.AddRefitClient<IFileAnalysisServiceApi>().ConfigureHttpClient((serviceProvider, client) =>
        {
            var clientOptions = serviceProvider.GetRequiredService<IOptions<FileAnalysisServiceOptions>>();

            client.BaseAddress = new Uri(clientOptions.Value.BaseUrl);
        });

        services.AddScoped<ISubmissionRepository, SubmissionRepository>();
        services.AddScoped<IArtifactStorage, FileStoringServiceClient>();
        services.AddScoped<FileAnalysisServiceClient>();

        services.AddScoped<IFileAnalysisService>(
            provider => provider.GetRequiredService<FileAnalysisServiceClient>());

        services.AddScoped<IBuildReportProvider>(
            provider => provider.GetRequiredService<FileAnalysisServiceClient>());

        return services;
    }
}
