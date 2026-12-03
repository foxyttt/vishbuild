using FileStoringService.UseCases.Interfaces;

namespace FileStoringService.UseCases.SaveArtifact;

public sealed class SaveArtifactRequestHandler : ISaveArtifactRequestHandler
{
    private readonly IArtifactRepository _artifactRepository;

    public SaveArtifactRequestHandler(IArtifactRepository artifactRepository)
    {
        ArgumentNullException.ThrowIfNull(artifactRepository);

        _artifactRepository = artifactRepository;
    }

    public async Task<SaveArtifactResponse> HandleAsync(SaveArtifactRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var artifact = await _artifactRepository.SaveAsync(request.FileName, request.Content, cancellationToken);

        return new SaveArtifactResponse(artifact.Id);
    }
}
