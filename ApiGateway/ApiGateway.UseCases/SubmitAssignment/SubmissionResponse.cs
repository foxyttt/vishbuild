using ApiGateway.UseCases.GetAssignmentSubmissions;

namespace ApiGateway.UseCases.SubmitAssignment;

public sealed record SubmissionResponse(Guid SubmissionId, Guid ArtifactId, BuildReportDto BuildReport);
