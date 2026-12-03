using FileAnalysisService.UseCases.AnalyseFile;
using FileAnalysisService.UseCases.GetAssignmentReports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FileAnalysisService.Presentation.Endpoints;

public static class FileAnalysisEndpoints
{
    public static WebApplication MapFileAnalysisEndpoints(this WebApplication app)
    {
        app.MapGroup("/api")
            .WithTags("File Analysis")
            .MapAnalyseFile()
            .MapGetAssignmentReports();

        return app;
    }

    private static RouteGroupBuilder MapAnalyseFile(this RouteGroupBuilder group)
    {
        group.MapPost("/reports", async (AnalyseFileRequest request, IAnalyseFileRequestHandler handler, CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(request, cancellationToken);
            return Results.Ok(response);
        })
        .WithName("AnalyseFile")
        .WithSummary("Analyse file")
        .WithDescription("Analyse if file can be built");

        return group;
    }

    private static RouteGroupBuilder MapGetAssignmentReports(this RouteGroupBuilder group)
    {
        group.MapGet("/assignments/{assignmentId:guid}/reports", async (Guid assignmentId, IGetAssignmentReportsRequestHandler handler, CancellationToken cancellationToken) =>
        {
            var request = new GetAssignmentReportsRequest(assignmentId);
            var response = await handler.HandleAsync(request, cancellationToken);
            return Results.Ok(response); 
        })
        .WithName("GetAssignmentReports")
        .WithSummary("Get reports by assignment")
        .WithDescription("Get all reports from this assignment");

        return group;
    }
}
