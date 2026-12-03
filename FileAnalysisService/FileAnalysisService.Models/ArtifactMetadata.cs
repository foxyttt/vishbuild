namespace FileAnalysisService.Models.ExternalModels;

public sealed record ArtifactMetadata
{
    public Guid Id { get; }
    public string FileName { get; }
    public long Size { get; }

    public ArtifactMetadata(Guid id, string fileName, long size)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid artifact ID.");

        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        if (size < 0)
            throw new ArgumentOutOfRangeException(nameof(size));

        Id = id;
        FileName = fileName;
        Size = size;
    }
}
