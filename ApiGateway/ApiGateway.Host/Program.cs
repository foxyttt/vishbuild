using ApiGateway.Infrastructure;
using ApiGateway.Presentation.Endpoints;
using ApiGateway.UseCases;
using ApiGateway.Host.Exceptions;

namespace ApiGateway.Host;

internal class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddUseCases()
            .AddInfrastructure();

        builder.Services.AddOpenApi();
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        var app = builder.Build();

        app.UseExceptionHandler();

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "API Gateway");
        });

        app.MapApiGatewayEndpoints();
        app.MapBuildReportPageEndpoints();

        app.Run();
    }
}
