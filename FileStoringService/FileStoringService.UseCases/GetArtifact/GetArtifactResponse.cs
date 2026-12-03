namespace FileStoringService.UseCases.GetArtifact;

public sealed record GetArtifactResponse(Guid Id, string FileName, long Size, DateTimeOffset CreatedAt);
