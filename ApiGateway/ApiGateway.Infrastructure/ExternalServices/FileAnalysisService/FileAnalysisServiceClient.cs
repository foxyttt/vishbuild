using ApiGateway.Infrastructure.ExternalServices.FileAnalysisService.DTOs;
using ApiGateway.UseCases.GetAssignmentSubmissions;
using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService;

internal sealed class FileAnalysisServiceClient : IFileAnalysisService, IBuildReportProvider
{
    private readonly IFileAnalysisServiceApi _fileAnalysisServiceApi;

    public FileAnalysisServiceClient(IFileAnalysisServiceApi fileAnalysisServiceApi)
    {
        ArgumentNullException.ThrowIfNull(fileAnalysisServiceApi);

        _fileAnalysisServiceApi = fileAnalysisServiceApi;
    }

    public async Task<BuildReportDto> AnalyseAsync(Guid assignmentId, Guid artifactId, CancellationToken cancellationToken = default)
    {
        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID", nameof(assignmentId));

        if (artifactId == Guid.Empty)
            throw new ArgumentException("Invalid artifact ID", nameof(artifactId));

        var request = new AnalyseFileRequestDto(assignmentId, artifactId);

        var response = await _fileAnalysisServiceApi.AnalyseAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"File Analysis Service returned HTTP {(int)response.StatusCode} ({response.StatusCode}).", 
                response.Error);

        if (response.Content == null)
            throw new HttpRequestException("File Analysis Service returned an empty response.");

        var report = FileAnalysisServiceMapper.ToBuildReportDto(response.Content);

        return report;
    }

    public async Task<IReadOnlyCollection<BuildReportDto>> GetByAssignmentIdAsync(Guid assignmentId, CancellationToken cancellationToken = default)
    {
        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID", nameof(assignmentId));

        var response = await _fileAnalysisServiceApi.GetByAssignmentIdAsync(assignmentId, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"File Analysis Service returned HTTP {(int)response.StatusCode} ({response.StatusCode}).",
                response.Error);

        if (response.Content == null)
            throw new HttpRequestException("File Analysis Service returned an empty response.");

        return response.Content.Reports.Select(FileAnalysisServiceMapper.ToBuildReportDto).ToArray();
    }
}
