using FileStoringService.Models;
using FileStoringService.UseCases.Interfaces;
using Microsoft.Extensions.Options;
using System.Runtime.InteropServices.Marshalling;
using System.Text.Json;

namespace FileStoringService.Infrastructure.Repositories;

internal sealed class ArtifactRepository : IArtifactRepository
{
    private readonly ArtifactStorageOptions _options;

    public ArtifactRepository(IOptions<ArtifactStorageOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
    }

    private string GetArtifactDirectory(Guid artifactId)
    {
        return Path.Combine(_options.RootPath, artifactId.ToString());
    }

    private string GetContentPath(Guid artifactId)
    {
        return Path.Combine(GetArtifactDirectory(artifactId), "content.zip");
    }

    private string GetMetadataPath(Guid artifactId)
    {
        return Path.Combine(GetArtifactDirectory(artifactId), "metadata.json");
    }

    public async Task<Artifact> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentNullException.ThrowIfNull(content);

        Directory.CreateDirectory(_options.RootPath);

        var tempPath = Path.Combine(_options.RootPath, $"{Guid.NewGuid():N}.tmp");
        var isSuccess = false;
        string? artifactDirectory = null;

        try
        {
            await using (var fileStream = new FileStream(
                tempPath, FileMode.CreateNew, FileAccess.Write, 
                FileShare.None, 81920, FileOptions.Asynchronous))
            {
                await content.CopyToAsync(fileStream, cancellationToken);
            }

            var size = new FileInfo(tempPath).Length;
            var artifact = Artifact.Create(fileName, size);

            var metadata = new ArtifactMetadata(
                artifact.Id,
                artifact.FileName,
                artifact.Size,
                artifact.CreatedAt
            );

            artifactDirectory = GetArtifactDirectory(artifact.Id);
            Directory.CreateDirectory(artifactDirectory);

            File.Move(tempPath, GetContentPath(artifact.Id));

            await using var metadataStream = File.Create(GetMetadataPath(artifact.Id));

            await JsonSerializer.SerializeAsync(metadataStream, metadata, cancellationToken: cancellationToken);
            isSuccess = true;

            return artifact;
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);

            if (!isSuccess && artifactDirectory is not null && Directory.Exists(artifactDirectory))
                Directory.Delete(artifactDirectory, recursive: true);
        }
    }

    public async Task<Artifact?> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var metadataPath = GetMetadataPath(artifactId);

        if (!File.Exists(metadataPath))
            return null;

        await using var metadataStream = File.OpenRead(metadataPath);

        var metadata = await JsonSerializer.DeserializeAsync<ArtifactMetadata>(metadataStream, cancellationToken: cancellationToken);

        if (metadata is null)
            throw new InvalidDataException("Artifact metadata is empty.");

        if (metadata.Id != artifactId)
            throw new InvalidDataException("Artifact metadata ID does not match the requested ID.");

        return Artifact.Rehydrate(
            metadata.Id,
            metadata.FileName,
            metadata.Size,
            metadata.CreatedAt
        );
    }

    public Task<Stream?> GetContentAsync(Guid artifactId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var contentPath = GetContentPath(artifactId);

        if (!File.Exists(contentPath))
            return Task.FromResult<Stream?>(null);

        Stream file = File.OpenRead(contentPath);

        return Task.FromResult<Stream?>(file);
    }
}
