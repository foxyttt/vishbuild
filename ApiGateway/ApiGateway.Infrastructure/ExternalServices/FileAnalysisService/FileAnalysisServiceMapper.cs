using ApiGateway.Infrastructure.ExternalServices.FileAnalysisService.DTOs;
using ApiGateway.UseCases.GetAssignmentSubmissions;

namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService;

internal static class FileAnalysisServiceMapper
{
    public static BuildReportDto ToBuildReportDto(AnalyseFileResponseDto response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new BuildReportDto(
            response.ReportId,
            response.AssignmentId,
            response.FileId,
            response.Status,
            response.CreatedAt,
            response.Checks.Select(x => new UseCases.GetAssignmentSubmissions.CheckResultDto(x.CheckName, x.IsSuccessful, x.Message)).ToArray());
    }

    public static BuildReportDto ToBuildReportDto(BuildReportResponseDto response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new BuildReportDto(
            response.ReportId,
            response.AssignmentId,
            response.FileId,
            response.Status,
            response.CreatedAt,
            response.Checks.Select(x => new UseCases.GetAssignmentSubmissions.CheckResultDto(x.CheckName, x.IsSuccessful, x.Message)).ToArray());
    }
}
