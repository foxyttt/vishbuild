namespace ApiGateway.UseCases.SubmitAssignment;

public interface ISubmitAssignmentRequestHandler
{
    Task<SubmissionResponse> HandleAsync(SubmitAssignmentRequest request, CancellationToken cancellationToken = default);
}
