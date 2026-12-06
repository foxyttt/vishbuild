    using FileAnalysisService.Models.ExternalModels;
    using FileAnalysisService.UseCases.Exceptions;
    using FileAnalysisService.UseCases.Interfaces;
    using Refit;
    using System.Net;

    namespace FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;

    internal sealed class FileStoringServiceClient(IFileStoringServiceApi api) : IArtifactProvider
    {
        public async Task<ArtifactMetadata> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            ApiResponse<ArtifactMetadataDto> result;

            try
            {
                result = await api.GetByIdAsync(artifactId, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException ex)
            {
                throw new ArtifactProviderUnavailableException(ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ArtifactProviderUnavailableException(ex);
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (result.StatusCode == HttpStatusCode.NotFound)
                throw new ArtifactNotFoundException(artifactId);

            if (result.Error != null)
                throw new ArtifactProviderUnavailableException(result.Error);

            if (result.StatusCode == HttpStatusCode.OK)
            {
                if (result.Content == null)
                    throw new ArtifactProviderUnavailableException();

                return new ArtifactMetadata(
                    result.Content.Id,
                    result.Content.FileName,
                    result.Content.Size);
            }

            throw new ArtifactProviderUnavailableException();
        }

        public async Task<Stream> GetContentAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            Stream content;

            try
            {
                content = await api.GetContentAsync(artifactId, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException ex)
            {
                throw new ArtifactProviderUnavailableException(ex);
            }
            catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ArtifactNotFoundException(artifactId);
            }
            catch (ApiException ex)
            {
                throw new ArtifactProviderUnavailableException(ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ArtifactProviderUnavailableException(ex);
            }

            cancellationToken.ThrowIfCancellationRequested();

            return content;
        }
    }
