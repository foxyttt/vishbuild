using FileStoringService.UseCases.Interfaces;
using FileStoringService.UseCases.Exceptions;

namespace FileStoringService.UseCases.GetArtifact;

public sealed class GetArtifactRequestHandler : IGetArtifactRequestHandler
{
    private readonly IArtifactRepository _artifactRepository;

    public GetArtifactRequestHandler(IArtifactRepository artifactRepository)
    {
        ArgumentNullException.ThrowIfNull(artifactRepository);

        _artifactRepository = artifactRepository;
    }

    public async Task<GetArtifactResponse> HandleAsync(GetArtifactRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var artifact = await _artifactRepository.GetByIdAsync(request.ArtifactId, cancellationToken);

        if (artifact == null)
            throw new ArtifactNotFoundException(request.ArtifactId);

        return GetArtifactMapper.ToResponse(artifact);
    }
}
