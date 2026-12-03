using FileAnalysisService.Models.Entities;

namespace FileAnalysisService.UseCases.Interfaces;

public interface IBuildReportRepository
{
    Task SaveAsync(BuildReport report, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<BuildReport>> GetByAssignmentIdAsync(Guid assignmentId, CancellationToken cancellationToken = default);
}