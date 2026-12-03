using FileAnalysisService.Infrastructure.StorageModels;
using FileAnalysisService.Models.Entities;
using FileAnalysisService.Models.ValueObjects;

namespace FileAnalysisService.Infrastructure.Mappers;

internal static class BuildReportStorageMapper
{
    public static BuildReportStorageModel ToStorageModel(BuildReport report)
    {
        return new BuildReportStorageModel(
            report.Id,
            report.AssignmentId,
            report.FileId,
            report.CreatedAt,
            report.Checks.Select(x => new CheckResultStorageModel(x.CheckName, x.IsSuccessful, x.Message)).ToArray()
        );
    }

    public static BuildReport ToDomain(BuildReportStorageModel model)
    {
        var checks = model.Checks.Select(x => CheckResult.Create(x.CheckName, x.IsSuccessful, x.Message)).ToArray();

        return BuildReport.Rehydrate(model.Id, model.AssignmentId, model.FileId, model.CreatedAt,  checks);
    }
}
