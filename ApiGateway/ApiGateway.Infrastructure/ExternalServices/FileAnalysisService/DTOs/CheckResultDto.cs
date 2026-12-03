namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService.DTOs;

internal sealed record CheckResultDto(string CheckName, bool IsSuccessful, string Message);
