namespace FileStoringService.UseCases.Exceptions;

public sealed class ArtifactNotFoundException : Exception
{
    public ArtifactNotFoundException(Guid artifactId) : base($"Artifact with ID '{artifactId}' was not found.") {}
}
