namespace FileAnalysisService.UseCases.Exceptions;

public sealed class ArtifactNotFoundException : Exception
{
    public Guid ArtifactId { get; }

    public ArtifactNotFoundException(Guid artifactId) : base($"Artifact with ID '{artifactId}' was not found.")
    {
        ArtifactId = artifactId;
    }
}
