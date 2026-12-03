using FileAnalysisService.Infrastructure;
using FileAnalysisService.Presentation.Endpoints;
using FileAnalysisService.UseCases;

namespace FileAnalysisService.Host;

internal class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddUseCases()
            .AddInfrastructure();

        builder.Services.AddOpenApi();

        var app = builder.Build();

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "File Analysis Service");
        });

        app.MapFileAnalysisEndpoints();

        app.Run();
    }
}