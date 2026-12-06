using FileStoringService.UseCases.SaveArtifact;
using FileStoringService.UseCases.GetArtifact;
using FileStoringService.UseCases.GetArtifactContent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FileStoringService.Presentation.Endpoints;

public static class FileStoringEndpoints
{
    public static WebApplication MapFileStoringEndpoints(this WebApplication app)
    {
        app.MapGroup("/api")
            .WithTags("File Storing")
            .MapSaveArtifact()
            .MapGetArtifact()
            .MapGetArtifactContent();

        return app;
    }

    private static RouteGroupBuilder MapSaveArtifact(this RouteGroupBuilder group)
    {
        group.MapPost("/files", async (IFormFile file, ISaveArtifactRequestHandler handler, CancellationToken cancellationToken) =>
        {
            await using var stream = file.OpenReadStream();

            var request = new SaveArtifactRequest(file.FileName, stream);
            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .DisableAntiforgery()
        .WithName("SaveArtifact")
        .WithSummary("Save artifact")
        .WithDescription("Save uploaded file and return its identifier");

        return group;
    }

    private static RouteGroupBuilder MapGetArtifact(this RouteGroupBuilder group)
    {
        group.MapGet("/files/{fileId:guid}", async (Guid fileId, IGetArtifactRequestHandler handler, CancellationToken cancellationToken) =>
        {
            var request = new GetArtifactRequest(fileId);
            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("GetArtifact")
        .WithSummary("Get artifact metadata")
        .WithDescription("Get metadata for stored artifact");

        return group;
    }

    private static RouteGroupBuilder MapGetArtifactContent(this RouteGroupBuilder group)
    {
        group.MapGet("/files/{fileId:guid}/content", async (Guid fileId, IGetArtifactContentRequestHandler handler, 
            CancellationToken cancellationToken) =>
        {
            var request = new GetArtifactContentRequest(fileId);
            var content = await handler.HandleAsync(request, cancellationToken);

            return Results.File(content, "application/zip");
        })
        .WithName("GetArtifactContent")
        .WithSummary("Get artifact content")
        .WithDescription("Get the content of a stored artifact");

        return group;
    }
}
