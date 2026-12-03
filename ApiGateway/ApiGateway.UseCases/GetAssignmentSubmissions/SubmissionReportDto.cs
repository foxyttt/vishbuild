namespace ApiGateway.UseCases.GetAssignmentSubmissions;

public sealed record SubmissionReportDto(Guid SubmissionId, Guid StudentId, Guid ArtifactId,
    DateTimeOffset SubmittedAt, BuildReportDto? BuildReport);
