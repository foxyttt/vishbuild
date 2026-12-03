namespace ApiGateway.UseCases.GetAssignmentSubmissions;

public sealed record BuildReportDto(Guid ReportId, Guid AssignmentId, Guid FileId, int Status, 
    DateTimeOffset CreatedAt, IReadOnlyCollection<CheckResultDto> Checks);
