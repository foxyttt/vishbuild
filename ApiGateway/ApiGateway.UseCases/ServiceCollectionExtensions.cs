using ApiGateway.UseCases.GetAssignmentSubmissions;
using ApiGateway.UseCases.Interfaces;
using ApiGateway.UseCases.SubmitAssignment;
using Microsoft.Extensions.DependencyInjection;

namespace ApiGateway.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ISubmitAssignmentRequestHandler, SubmitAssignmentRequestHandler>();
        services.AddScoped<IGetAssignmentSubmissionsRequestHandler, GetAssignmentSubmissionsRequestHandler>();

        return services;
    }
}
