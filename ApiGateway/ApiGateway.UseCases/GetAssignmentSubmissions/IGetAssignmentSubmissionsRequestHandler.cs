namespace ApiGateway.UseCases.GetAssignmentSubmissions;

public interface IGetAssignmentSubmissionsRequestHandler
{
    Task<GetAssignmentSubmissionsResponse> HandleAsync(GetAssignmentSubmissionsRequest request,
        CancellationToken cancellationToken = default);
}
