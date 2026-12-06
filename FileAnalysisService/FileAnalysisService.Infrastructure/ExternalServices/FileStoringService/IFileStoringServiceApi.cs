using Refit;

namespace FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;

internal interface IFileStoringServiceApi
{
    [Get("/api/files/{fileId}")]
    Task<ApiResponse<ArtifactMetadataDto>> GetByIdAsync(Guid fileId, CancellationToken cancellationToken = default);

    [Get("/api/files/{fileId}/content")]
    Task<Stream> GetContentAsync(Guid fileId, CancellationToken cancellationToken = default);
}
