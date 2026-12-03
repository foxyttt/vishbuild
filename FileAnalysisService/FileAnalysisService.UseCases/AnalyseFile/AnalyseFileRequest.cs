namespace FileAnalysisService.UseCases.AnalyseFile;

public sealed record AnalyseFileRequest(
    Guid AssignmentId,
    Guid FileId
);
