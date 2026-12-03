namespace FileAnalysisService.UseCases.AnalyseFile;

public sealed record CheckResultResponse(
    string CheckName,
    bool IsSuccessful,
    string Message
);
