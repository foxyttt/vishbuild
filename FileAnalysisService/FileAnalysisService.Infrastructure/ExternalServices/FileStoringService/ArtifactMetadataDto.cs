namespace FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;

internal sealed record ArtifactMetadataDto(
    Guid Id,
    string FileName,
    long Size
);
