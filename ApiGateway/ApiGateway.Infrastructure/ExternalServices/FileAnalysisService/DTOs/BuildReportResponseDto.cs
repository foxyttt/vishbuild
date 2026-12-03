namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService.DTOs;

internal sealed record BuildReportResponseDto(Guid ReportId, Guid AssignmentId, Guid FileId, int Status,
    DateTimeOffset CreatedAt, IReadOnlyCollection<CheckResultDto> Checks);
