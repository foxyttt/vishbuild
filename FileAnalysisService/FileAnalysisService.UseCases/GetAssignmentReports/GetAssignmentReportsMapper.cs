using FileAnalysisService.Models.Entities;

namespace FileAnalysisService.UseCases.GetAssignmentReports;

public static class GetAssignmentReportsMapper
{
    public static GetAssignmentReportsResponse ToResponse(IReadOnlyCollection<BuildReport> reports)
    {
        ArgumentNullException.ThrowIfNull(reports);

        return new GetAssignmentReportsResponse(
            reports.Select(report => new BuildReportResponse(
                report.Id,
                report.AssignmentId,
                report.FileId,
                report.Status,
                report.CreatedAt,
                report.Checks.Select(check => new CheckResultResponse(check.CheckName, check.IsSuccessful, check.Message)).ToArray()
            )).ToArray()
        );
    }
}
