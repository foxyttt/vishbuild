namespace FileAnalysisService.Models.ValueObjects;

public sealed class AnalysisResult
{
    public IReadOnlyCollection<CheckResult> Checks { get; }

    public AnalysisResult(IEnumerable<CheckResult> checks)
    {
        ArgumentNullException.ThrowIfNull(checks);

        var results = checks.ToArray();

        if (results.Length == 0)
            throw new ArgumentException("Analysis must contain at least one check.", nameof(checks));

        if (results.Any(x => x is null))
            throw new ArgumentException("Check results cannot contain null.", nameof(checks));

        Checks = Array.AsReadOnly(results);
    }
}
