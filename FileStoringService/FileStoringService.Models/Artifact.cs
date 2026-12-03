namespace FileStoringService.Models;

public sealed class Artifact
{
    public Guid Id { get; }
    public string FileName { get; }
    public long Size { get; }
    public DateTimeOffset CreatedAt { get; }

    private Artifact(Guid id, string fileName, long size, DateTimeOffset createdAt)
    {
        Id = id;
        FileName = fileName;
        Size = size;
        CreatedAt = createdAt;
    }

    public static Artifact Create(string fileName, long size)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentOutOfRangeException.ThrowIfNegative(size);

        return new Artifact(
            Guid.NewGuid(),
            fileName,
            size,
            DateTimeOffset.UtcNow
        );
    }

    public static Artifact Rehydrate(Guid id, string fileName, long size, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        ArgumentOutOfRangeException.ThrowIfEqual(id, Guid.Empty);

        return new Artifact(id, fileName, size, createdAt);
    }
}
