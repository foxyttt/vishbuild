using ApiGateway.Models;

namespace ApiGateway.UseCases.GetAssignmentSubmissions;

internal static class GetAssignmentSubmissionsMapper
{
    public static SubmissionReportDto ToDto(Submission submission, BuildReportDto? buildReport)
    {
        ArgumentNullException.ThrowIfNull(submission);

        return new SubmissionReportDto(
            submission.Id,
            submission.StudentId,
            submission.ArtifactId,
            submission.SubmittedAt,
            buildReport);
    }

    public static GetAssignmentSubmissionsResponse ToResponse(Guid assignmentId, IReadOnlyCollection<SubmissionReportDto> submissions)
    {
        return new GetAssignmentSubmissionsResponse(assignmentId, submissions);
    }
}
