using FileAnalysisService.Models.ExternalModels;
using FileAnalysisService.Models.ValueObjects;

namespace FileAnalysisService.Models.Services;

public sealed class FileAnalyzer
{
    public AnalysisResult Analyze(ArtifactMetadata artifact)
    {
        ArgumentNullException.ThrowIfNull(artifact);

        var check = CheckResult.Create(
            "FileSizeCheck", 
            artifact.Size > 0, 
            artifact.Size > 0 
                ? "File is not empty." 
                : "File is empty."
        );

        return new AnalysisResult([check]);
    }
}
