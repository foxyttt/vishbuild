using FileAnalysisService.UseCases.GetAssignmentReports;

public interface IGetAssignmentReportsRequestHandler
{
    Task<GetAssignmentReportsResponse> HandleAsync(
        GetAssignmentReportsRequest request,
        CancellationToken cancellationToken = default
    );
}
