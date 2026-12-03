using FileAnalysisService.Models.Services;
using FileAnalysisService.UseCases.AnalyseFile;
using FileAnalysisService.UseCases.GetAssignmentReports;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysisService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IAnalyseFileRequestHandler, AnalyseFileRequestHandler>();
        services.AddScoped<IGetAssignmentReportsRequestHandler, GetAssignmentReportsRequestHandler>();
        services.AddScoped<FileAnalyzer>();

        return services;
    }
}
