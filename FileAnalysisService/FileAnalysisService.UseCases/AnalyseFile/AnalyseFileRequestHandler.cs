using FileAnalysisService.Models.Entities;
using FileAnalysisService.Models.Services;
using FileAnalysisService.UseCases.Interfaces;

namespace FileAnalysisService.UseCases.AnalyseFile;

public sealed class AnalyseFileRequestHandler : IAnalyseFileRequestHandler
{
    private readonly IArtifactProvider _artifactProvider;
    private readonly FileAnalyzer _fileAnalyzer;
    private readonly IBuildReportRepository _reportRepository;

    public AnalyseFileRequestHandler(IArtifactProvider artifactProvider, FileAnalyzer fileAnalyzer, IBuildReportRepository reportRepository)
    {
        ArgumentNullException.ThrowIfNull(artifactProvider);
        ArgumentNullException.ThrowIfNull(fileAnalyzer);
        ArgumentNullException.ThrowIfNull(reportRepository);

        _artifactProvider = artifactProvider;
        _fileAnalyzer = fileAnalyzer;
        _reportRepository = reportRepository;
    }

    public async Task<AnalyseFileResponse> HandleAsync(AnalyseFileRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.AssignmentId == Guid.Empty)
            throw new ArgumentException("Assignment ID cannot be empty.", nameof(request.AssignmentId));

        if (request.FileId == Guid.Empty)
            throw new ArgumentException("File ID cannot be empty.", nameof(request.FileId));

        var artifact = await _artifactProvider.GetByIdAsync(request.FileId, cancellationToken);

        await using var content = await _artifactProvider.GetContentAsync(request.FileId, cancellationToken);

        var analysisResult = _fileAnalyzer.Analyze(artifact, content);

        var report = BuildReport.Create(request.AssignmentId, request.FileId, analysisResult);

        var response = AnalyseFileMapper.ToResponse(report);

        await _reportRepository.SaveAsync(report, cancellationToken);

        return response;
    }
}