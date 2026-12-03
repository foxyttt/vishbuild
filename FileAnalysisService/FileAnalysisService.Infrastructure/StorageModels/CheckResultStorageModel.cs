namespace FileAnalysisService.Infrastructure.StorageModels;

internal sealed record CheckResultStorageModel(string CheckName, bool IsSuccessful, string Message);
