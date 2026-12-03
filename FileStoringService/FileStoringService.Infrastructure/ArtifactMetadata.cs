namespace FileStoringService.Infrastructure;

internal sealed record ArtifactMetadata(Guid Id, string FileName, long Size, DateTimeOffset CreatedAt);
