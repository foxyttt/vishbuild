namespace FileAnalysisService.Models.ValueObjects;

public sealed record CheckResult
{
    public string CheckName { get; }
    public bool IsSuccessful { get; }
    public string Message { get; }

    private CheckResult(string checkName, bool isSuccessful, string message)
    {
        CheckName = checkName;
        IsSuccessful = isSuccessful;
        Message = message;
    }

    public static CheckResult Create(string checkName, bool isSuccessful, string message)
    {
        if (string.IsNullOrWhiteSpace(checkName))
            throw new ArgumentException("Check name cannot be empty.", nameof(checkName));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Check mesaage cannot be empty.", nameof(message));

        return new CheckResult(checkName, isSuccessful, message);
    }
}
