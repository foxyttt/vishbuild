namespace FileStoringService.UseCases.GetArtifact;

public interface IGetArtifactRequestHandler
{
    Task<GetArtifactResponse> HandleAsync(GetArtifactRequest request, CancellationToken cancellationToken = default);
}
