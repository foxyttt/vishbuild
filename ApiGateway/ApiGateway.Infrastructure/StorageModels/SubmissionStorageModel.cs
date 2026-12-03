namespace ApiGateway.Infrastructure.StorageModels;

internal sealed record SubmissionStorageModel(Guid Id, Guid StudentId, Guid AssignmentId, Guid ArtifactId, Guid BuildReportId, DateTimeOffset SubmittedAt);
