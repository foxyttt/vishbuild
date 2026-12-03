namespace FileAnalysisService.UseCases.Exceptions;

public sealed class ArtifactProviderUnavailableException : Exception
{
    public ArtifactProviderUnavailableException()  : base("File Storing Service is unavailable.") {}

    public ArtifactProviderUnavailableException(Exception innerException)
        : base("File Storing Service is unavailable.", innerException) {}
}
