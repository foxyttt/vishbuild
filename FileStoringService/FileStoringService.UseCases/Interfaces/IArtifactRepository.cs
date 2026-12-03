using FileStoringService.Models;

namespace FileStoringService.UseCases.Interfaces;

public interface IArtifactRepository
{
    Task<Artifact> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default);

    Task<Artifact?> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default);
}
