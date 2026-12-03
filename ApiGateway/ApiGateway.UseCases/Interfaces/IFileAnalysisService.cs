using ApiGateway.UseCases.GetAssignmentSubmissions;

namespace ApiGateway.UseCases.Interfaces;

public interface IFileAnalysisService
{
    Task<BuildReportDto> AnalyseAsync(Guid assignmentId, Guid artifactId, CancellationToken cancellationToken = default);
}
