namespace FileAnalysisService.UseCases.AnalyseFile;

public interface IAnalyseFileRequestHandler
{
    Task<AnalyseFileResponse> HandleAsync(
        AnalyseFileRequest request,
        CancellationToken cancellationToken = default
    );
}
