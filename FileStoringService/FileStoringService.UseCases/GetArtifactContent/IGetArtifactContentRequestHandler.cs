namespace FileStoringService.UseCases.GetArtifactContent;

public interface IGetArtifactContentRequestHandler
{
    Task<Stream> HandleAsync(GetArtifactContentRequest request, CancellationToken cancellationToken = default);
}
