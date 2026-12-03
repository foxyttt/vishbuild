using Refit;

namespace ApiGateway.Infrastructure.ExternalServices.FileStoringService;

internal interface IFileStoringServiceApi
{
    [Multipart]
    [Post("/api/files")]
    Task<ApiResponse<SaveArtifactResponse>> SaveAsync([AliasAs("file")] StreamPart streamPart, CancellationToken cancellationToken = default);
}