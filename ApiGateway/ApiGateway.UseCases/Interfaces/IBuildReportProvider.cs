using ApiGateway.UseCases.GetAssignmentSubmissions;

namespace ApiGateway.UseCases.Interfaces;

public interface IBuildReportProvider
{
    Task<IReadOnlyCollection<BuildReportDto>> GetByAssignmentIdAsync(Guid assignmentId, CancellationToken cancellationToken = default);
}
