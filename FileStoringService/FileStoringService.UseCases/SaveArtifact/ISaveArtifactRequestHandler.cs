namespace FileStoringService.UseCases.SaveArtifact;

public interface ISaveArtifactRequestHandler
{
    Task<SaveArtifactResponse> HandleAsync(SaveArtifactRequest request, CancellationToken cancellationToken = default);
}
