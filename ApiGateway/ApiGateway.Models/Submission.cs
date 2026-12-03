namespace ApiGateway.Models;

public sealed class Submission
{
    public Guid Id { get; }
    public Guid StudentId { get; }
    public Guid AssignmentId { get; }
    public Guid ArtifactId { get; }
    public Guid BuildReportId { get; }
    public DateTimeOffset SubmittedAt { get; }

    private Submission(Guid id, Guid studentId, Guid assignmentId, Guid artifactId, Guid buildReportId, DateTimeOffset submittedAt)
    {
        Id = id;
        StudentId = studentId;
        AssignmentId = assignmentId;
        ArtifactId = artifactId;
        BuildReportId = buildReportId;
        SubmittedAt = submittedAt;
    }

    public static Submission Create(Guid studentId, Guid assignmentId, Guid artifactId, Guid buildReportId)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Invalid student ID.", nameof(studentId));

        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID.", nameof(assignmentId));

        if (artifactId == Guid.Empty)
            throw new ArgumentException("Invalid artifact ID.", nameof(artifactId));

        if (buildReportId == Guid.Empty)
            throw new ArgumentException("Invalid report ID.", nameof(buildReportId));

        return new Submission(Guid.NewGuid(), studentId, assignmentId, artifactId, buildReportId, DateTimeOffset.UtcNow);
    }

    public static Submission Rehydrate(Guid id, Guid studentId, Guid assignmentId, Guid artifactId, Guid buildReportId, DateTimeOffset submittedAt)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid id", nameof(id));

        if (studentId == Guid.Empty)
            throw new ArgumentException("Invalid student ID.", nameof(studentId));

        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID.", nameof(assignmentId));

        if (artifactId == Guid.Empty)
            throw new ArgumentException("Invalid artifact ID.", nameof(artifactId));

        if (buildReportId == Guid.Empty)
            throw new ArgumentException("Invalid report ID.", nameof(buildReportId));

        return new Submission(id, studentId, assignmentId, artifactId, buildReportId, submittedAt);
    }
}
