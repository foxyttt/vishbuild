using ApiGateway.UseCases.Interfaces;
using Refit;

namespace ApiGateway.Infrastructure.ExternalServices.FileStoringService;

internal sealed class FileStoringServiceClient : IArtifactStorage
{
    private readonly IFileStoringServiceApi _fileStoringServiceApi;

    public FileStoringServiceClient(IFileStoringServiceApi fileStoringServiceApi)
    {
        ArgumentNullException.ThrowIfNull(fileStoringServiceApi);

        _fileStoringServiceApi = fileStoringServiceApi;
    }

    public async Task<Guid> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        var streamPart = new StreamPart(content, fileName, "application/zip");

        var response = await _fileStoringServiceApi.SaveAsync(streamPart, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"File Storing Service returned HTTP {(int)response.StatusCode} ({response.StatusCode}).", 
                response.Error);

        if (response.Content == null)
            throw new HttpRequestException("File Storing Service returned an empty response.");

        var artifactId = response.Content.ArtifactId;

        return artifactId;
    }
}
