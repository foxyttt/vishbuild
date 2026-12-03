using Refit;

namespace FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;

internal interface IFileStoringServiceApi
{
    [Get("/api/files/{fileId}")]
    Task<ApiResponse<ArtifactMetadataDto>> GetByIdAsync(Guid fileId, CancellationToken cancellationToken = default);
}
