using ApiGateway.Models;
using ApiGateway.Infrastructure.StorageModels;

namespace ApiGateway.Infrastructure.Mappers;

internal static class SubmissionStorageMapper
{
    public static SubmissionStorageModel ToStorageModel(Submission submission)
    {
        return new SubmissionStorageModel(
            submission.Id,
            submission.StudentId,
            submission.AssignmentId,
            submission.ArtifactId,
            submission.BuildReportId,
            submission.SubmittedAt
        );
    }

    public static Submission ToDomain(SubmissionStorageModel model)
    {
        return Submission.Rehydrate(
            model.Id, 
            model.StudentId, 
            model.AssignmentId, 
            model.ArtifactId, 
            model.BuildReportId, 
            model.SubmittedAt
        );
    }
}
