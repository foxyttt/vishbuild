using FileAnalysisService.Models.ExternalModels;

namespace FileAnalysisService.UseCases.Interfaces;

public interface IArtifactProvider
{
    Task<ArtifactMetadata> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default);

    Task<Stream> GetContentAsync(Guid artifactId, CancellationToken cancellationToken = default);
}
