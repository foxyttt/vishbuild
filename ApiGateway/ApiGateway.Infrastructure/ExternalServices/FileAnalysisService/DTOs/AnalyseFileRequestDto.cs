namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService.DTOs;

internal sealed record AnalyseFileRequestDto(Guid AssignmentId, Guid FileId);
