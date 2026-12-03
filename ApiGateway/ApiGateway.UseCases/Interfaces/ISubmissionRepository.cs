using ApiGateway.Models;

namespace ApiGateway.UseCases.Interfaces;

public interface ISubmissionRepository
{
    Task SaveAsync(Submission submission, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Submission>> GetByAssignmentIdAsync(Guid assignmentId, CancellationToken cancellationToken = default);
}
