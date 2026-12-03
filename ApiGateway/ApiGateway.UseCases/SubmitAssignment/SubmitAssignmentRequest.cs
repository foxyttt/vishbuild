namespace ApiGateway.UseCases.SubmitAssignment;

public sealed record SubmitAssignmentRequest(Guid StudentId, Guid AssignmentId, string FileName, Stream FileContent);
