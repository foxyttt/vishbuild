namespace ApiGateway.UseCases.GetAssignmentSubmissions;

public sealed record CheckResultDto(string CheckName, bool IsSuccessful, string Message);
