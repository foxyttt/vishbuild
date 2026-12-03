namespace ApiGateway.UseCases.GetAssignmentSubmissions;

public sealed record GetAssignmentSubmissionsResponse(Guid AssignmentId, IReadOnlyCollection<SubmissionReportDto> Submissions);
