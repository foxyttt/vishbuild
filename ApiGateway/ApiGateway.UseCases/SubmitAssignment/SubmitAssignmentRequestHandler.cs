using ApiGateway.Models;
using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.SubmitAssignment;

public sealed class SubmitAssignmentRequestHandler : ISubmitAssignmentRequestHandler
{
    private readonly IArtifactStorage _artifactStorage;
    private readonly IFileAnalysisService _fileAnalysisService;
    private readonly ISubmissionRepository _submissionRepository;

    public SubmitAssignmentRequestHandler(
        IArtifactStorage artifactStorage, 
        IFileAnalysisService fileAnalysisService, 
        ISubmissionRepository submissionRepository)
    {
        ArgumentNullException.ThrowIfNull(artifactStorage);
        ArgumentNullException.ThrowIfNull(fileAnalysisService);
        ArgumentNullException.ThrowIfNull(submissionRepository);

        _artifactStorage = artifactStorage;
        _fileAnalysisService = fileAnalysisService;
        _submissionRepository = submissionRepository;
    }

    public async Task<SubmissionResponse> HandleAsync(SubmitAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.AssignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID.", nameof(request.AssignmentId));

        if (request.StudentId == Guid.Empty)
            throw new ArgumentException("Invalid student ID.", nameof(request.StudentId));

        ArgumentException.ThrowIfNullOrWhiteSpace(request.FileName);

        ArgumentNullException.ThrowIfNull(request.FileContent);

        var artifactId = await _artifactStorage.SaveAsync(request.FileName, request.FileContent, cancellationToken);

        var buildReport = await _fileAnalysisService.AnalyseAsync(request.AssignmentId, artifactId, cancellationToken);

        var submission = Submission.Create(request.StudentId, request.AssignmentId, artifactId, buildReport.ReportId);

        await _submissionRepository.SaveAsync(submission, cancellationToken);

        return new SubmissionResponse(submission.Id, artifactId, buildReport);
    }
}
