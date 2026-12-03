using ApiGateway.UseCases.SubmitAssignment;
using ApiGateway.UseCases.GetAssignmentSubmissions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ApiGateway.Presentation.Endpoints;

public static class ApiGatewayEndpoints
{
    public static WebApplication MapApiGatewayEndpoints(this WebApplication app)
    {
        app.MapGroup("/api")
            .WithTags("API Gateway")
            .MapSubmitAssignment()
            .MapGetAssignmentSubmissions();

        return app;
    }

    private static RouteGroupBuilder MapSubmitAssignment(this RouteGroupBuilder group)
    {
        group.MapPost("/submissions", async (Guid studentId, Guid assignmentId, IFormFile file,
            ISubmitAssignmentRequestHandler handler, CancellationToken cancellationToken) =>
        {
            await using var stream = file.OpenReadStream();

            var request = new SubmitAssignmentRequest(studentId, assignmentId, file.FileName, stream);

            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .DisableAntiforgery()
        .WithName("SubmitAssignment")
        .WithSummary("Submit assignment")
        .WithDescription("Upload an assignment file and start its analysis");

        return group;
    }

    private static RouteGroupBuilder MapGetAssignmentSubmissions(this RouteGroupBuilder group)
    {
        group.MapGet("/assignments/{assignmentId:guid}/reports", async (Guid assignmentId,
            IGetAssignmentSubmissionsRequestHandler handler, CancellationToken cancellationToken) =>
        {
            var request = new GetAssignmentSubmissionsRequest(assignmentId);

            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("GetAssignmentSubmissions")
        .WithSummary("Get submissions by assignment")
        .WithDescription("Get all submissions uploaded for assignment");

        return group;
    }
}
