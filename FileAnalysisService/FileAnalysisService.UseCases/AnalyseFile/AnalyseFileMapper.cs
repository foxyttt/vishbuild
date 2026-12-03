using FileAnalysisService.Models.Entities;

namespace FileAnalysisService.UseCases.AnalyseFile;

public static class AnalyseFileMapper
{
    public static AnalyseFileResponse ToResponse(BuildReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        return new AnalyseFileResponse(
            report.Id,
            report.AssignmentId,
            report.FileId,
            report.Status,
            report.CreatedAt,
            report.Checks.Select(check => new CheckResultResponse(check.CheckName, check.IsSuccessful, check.Message)).ToArray()
        );
    }
}
