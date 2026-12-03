using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.GetAssignmentSubmissions;

public sealed class GetAssignmentSubmissionsRequestHandler : IGetAssignmentSubmissionsRequestHandler
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IBuildReportProvider _buildReportProvider;

    public GetAssignmentSubmissionsRequestHandler(ISubmissionRepository submissionRepository,
        IBuildReportProvider buildReportProvider)
    {
        ArgumentNullException.ThrowIfNull(submissionRepository);
        ArgumentNullException.ThrowIfNull(buildReportProvider);

        _submissionRepository = submissionRepository;
        _buildReportProvider = buildReportProvider;
    }

    public async Task<GetAssignmentSubmissionsResponse> HandleAsync(GetAssignmentSubmissionsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.AssignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID", nameof(request.AssignmentId));

        var submissions = await _submissionRepository.GetByAssignmentIdAsync(request.AssignmentId, cancellationToken);

        var reports = await _buildReportProvider.GetByAssignmentIdAsync(request.AssignmentId, cancellationToken);

        var reportsById = reports.ToDictionary(report => report.ReportId);

        var submissionDtos = new List<SubmissionReportDto>();

        foreach (var submission in submissions)
        {
            reportsById.TryGetValue(submission.BuildReportId, out var report);

            submissionDtos.Add(GetAssignmentSubmissionsMapper.ToDto(submission, report));
        }

        return GetAssignmentSubmissionsMapper.ToResponse(request.AssignmentId, submissionDtos.AsReadOnly());
    }
}
