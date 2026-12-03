namespace FileAnalysisService.Infrastructure.StorageModels;

internal sealed record BuildReportStorageModel( Guid Id, Guid AssignmentId, Guid FileId, DateTime CreatedAt,
    IReadOnlyCollection<CheckResultStorageModel> Checks
);
