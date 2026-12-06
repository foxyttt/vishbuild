using FileAnalysisService.Models.ExternalModels;
using FileAnalysisService.Models.ValueObjects;
using System.IO.Compression;

namespace FileAnalysisService.Models.Services;

public sealed class FileAnalyzer
{
    public AnalysisResult Analyze(ArtifactMetadata artifact, Stream content)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        ArgumentNullException.ThrowIfNull(content);

        var fileSizeCheck = CheckResult.Create(
            "FileSizeCheck", 
            artifact.Size > 0, 
            artifact.Size > 0 
                ? "File is not empty." 
                : "File is empty."
        );

        bool isValidZip;
        string zipMessage;

        try
        {
            using var archive = new ZipArchive(content, ZipArchiveMode.Read, leaveOpen: true);

            isValidZip = archive.Entries.Any(entry => !string.IsNullOrEmpty(entry.Name));

            zipMessage = isValidZip ? "File is a valid ZIP archive." : "ZIP archive does not contain any files.";
        }
        catch (InvalidDataException)
        {
            isValidZip = false;
            zipMessage = "File is not a valid ZIP archive.";
        }
        catch (IOException)
        {
            isValidZip = false;
            zipMessage = "Failed to read ZIP archive.";
        }

        var zipCheck = CheckResult.Create(
            "ZipCheck",
            isValidZip,
            zipMessage
        );

        return new AnalysisResult([fileSizeCheck, zipCheck]);
    }
}
