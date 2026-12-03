using FileAnalysisService.Models.Enums;
using FileAnalysisService.Models.ValueObjects;

namespace FileAnalysisService.Models.Entities;

public sealed class BuildReport
{
    public Guid Id { get; }
    public Guid AssignmentId { get; }
    public Guid FileId { get; }
    public BuildStatus Status { get; }
    public DateTime CreatedAt { get; }
    public IReadOnlyCollection<CheckResult> Checks { get; }

    private BuildReport(Guid id, Guid assignmentId, Guid fileId, DateTime createdAt, IEnumerable<CheckResult> checks)
    {
        Id = id;
        AssignmentId = assignmentId;
        FileId = fileId;
        CreatedAt = createdAt;

        var results = checks.ToArray();
        Checks = Array.AsReadOnly(results);

        Status = results.All(x => x.IsSuccessful) ? BuildStatus.Success : BuildStatus.Failed;
    }

    public static BuildReport Create(Guid assignmentId, Guid fileId, AnalysisResult analysisResult)
    {
        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID.");

        if (fileId == Guid.Empty)
            throw new ArgumentException("Invalid file ID.");

        ArgumentNullException.ThrowIfNull(analysisResult);

        return new BuildReport(Guid.NewGuid(), assignmentId, fileId, DateTime.UtcNow, analysisResult.Checks);
    }

    public static BuildReport Rehydrate(Guid id, Guid assignmentId, Guid fileId, DateTime createdAt, IEnumerable<CheckResult> checks)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid report ID.");

        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID.");

        if (fileId == Guid.Empty)
            throw new ArgumentException("Invalid file ID.");

        ArgumentNullException.ThrowIfNull(checks);

        var results = checks.ToArray();

        if (results.Length == 0)
            throw new ArgumentException("At least one check result is required.");

        return new BuildReport(id, assignmentId, fileId, createdAt, results);
    }
}
