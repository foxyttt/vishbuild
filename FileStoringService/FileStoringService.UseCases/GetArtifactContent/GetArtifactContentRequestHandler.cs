using FileStoringService.UseCases.Exceptions;
using FileStoringService.UseCases.Interfaces;

namespace FileStoringService.UseCases.GetArtifactContent;

public sealed class GetArtifactContentRequestHandler : IGetArtifactContentRequestHandler
{
    private readonly IArtifactRepository _artifactRepository;

    public GetArtifactContentRequestHandler(IArtifactRepository artifactRepository)
    {
        ArgumentNullException.ThrowIfNull(artifactRepository);

        _artifactRepository = artifactRepository;
    }

    public async Task<Stream> HandleAsync(GetArtifactContentRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var content = await _artifactRepository.GetContentAsync(request.ArtifactId, cancellationToken);

        if (content is null)
            throw new ArtifactNotFoundException(request.ArtifactId);

        return content;
    }
}
