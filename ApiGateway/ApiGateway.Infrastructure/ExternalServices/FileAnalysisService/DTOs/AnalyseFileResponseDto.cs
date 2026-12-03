namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService.DTOs;

internal sealed record AnalyseFileResponseDto(Guid ReportId, Guid AssignmentId, Guid FileId, int Status, 
    DateTimeOffset CreatedAt, IReadOnlyCollection<CheckResultDto> Checks);
