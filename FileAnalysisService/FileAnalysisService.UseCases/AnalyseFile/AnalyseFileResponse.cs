using FileAnalysisService.Models.Enums;

namespace FileAnalysisService.UseCases.AnalyseFile;

public sealed record AnalyseFileResponse(
    Guid ReportId,
    Guid AssignmentId,
    Guid FileId,
    BuildStatus Status,
    DateTime CreatedAt,
    IReadOnlyCollection<CheckResultResponse> Checks
);
