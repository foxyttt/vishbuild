using ApiGateway.Infrastructure.ExternalServices.FileAnalysisService.DTOs;
using Refit;

namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService;

internal interface IFileAnalysisServiceApi
{
    [Post("/api/reports")]
    Task<ApiResponse<AnalyseFileResponseDto>> AnalyseAsync([Body] AnalyseFileRequestDto request, 
        CancellationToken cancellationToken = default);


    [Get("/api/assignments/{assignmentId}/reports")]
    Task<ApiResponse<GetAssignmentReportsResponseDto>> GetByAssignmentIdAsync(Guid assignmentId,
        CancellationToken cancellationToken = default);
}
