using FileStoringService.Infrastructure;
using FileStoringService.Presentation.Endpoints;
using FileStoringService.UseCases;

namespace FileStoringService.Host;

internal class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();

        builder.Services
            .AddUseCases()
            .AddInfrastructure(builder.Configuration);

        var app = builder.Build();

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "File Storing Service");
        });

        app.MapFileStoringEndpoints();

        app.Run();
    }
}
