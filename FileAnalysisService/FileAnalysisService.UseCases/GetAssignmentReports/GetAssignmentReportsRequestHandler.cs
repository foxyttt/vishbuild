using FileAnalysisService.UseCases.Interfaces;

namespace FileAnalysisService.UseCases.GetAssignmentReports;

public sealed class GetAssignmentReportsRequestHandler : IGetAssignmentReportsRequestHandler
{
    private readonly IBuildReportRepository _reportRepository;

    public GetAssignmentReportsRequestHandler(IBuildReportRepository reportRepository)
    {
        ArgumentNullException.ThrowIfNull(reportRepository);

        _reportRepository = reportRepository;
    }

    public async Task<GetAssignmentReportsResponse> HandleAsync(GetAssignmentReportsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.AssignmentId == Guid.Empty)
            throw new ArgumentException("Assignment ID cannot be empty.", nameof(request.AssignmentId));

        var reports = await _reportRepository.GetByAssignmentIdAsync(request.AssignmentId, cancellationToken);

        return GetAssignmentReportsMapper.ToResponse(reports);
    }
}
