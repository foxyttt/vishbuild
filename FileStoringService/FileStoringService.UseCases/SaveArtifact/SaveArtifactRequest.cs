namespace FileStoringService.UseCases.SaveArtifact;

public sealed record SaveArtifactRequest(string FileName, Stream Content);
