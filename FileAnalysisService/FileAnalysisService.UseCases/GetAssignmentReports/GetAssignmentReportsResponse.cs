using FileAnalysisService.Models.Enums;

namespace FileAnalysisService.UseCases.GetAssignmentReports;

public sealed record GetAssignmentReportsResponse(
    IReadOnlyCollection<BuildReportResponse> Reports
);

public sealed record BuildReportResponse(
    Guid ReportId,
    Guid AssignmentId,
    Guid FileId,
    BuildStatus Status,
    DateTime CreatedAt,
    IReadOnlyCollection<CheckResultResponse> Checks
);

public sealed record CheckResultResponse(
    string CheckName,
    bool IsSuccessful,
    string Message
);
