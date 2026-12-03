namespace ApiGateway.UseCases.Interfaces;

public interface IArtifactStorage
{
    Task<Guid> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default);
}
