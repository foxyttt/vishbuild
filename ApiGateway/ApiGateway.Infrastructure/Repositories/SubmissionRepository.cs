using ApiGateway.Infrastructure.Mappers;
using ApiGateway.Infrastructure.Options;
using ApiGateway.Infrastructure.StorageModels;
using ApiGateway.Models;
using ApiGateway.UseCases.Interfaces;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ApiGateway.Infrastructure.Repositories;

internal sealed class SubmissionRepository : ISubmissionRepository
{
    private readonly SubmissionStorageOptions _options;

    public SubmissionRepository(IOptions<SubmissionStorageOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
    }

    private string GetSubmissionPath(Guid submissionId) => Path.Combine(_options.RootPath, $"{submissionId}.json");

    private void EnsureStorageDirectoryExists()
    {
        Directory.CreateDirectory(_options.RootPath);
    }

    public async Task SaveAsync(Submission submission, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(submission);

        cancellationToken.ThrowIfCancellationRequested();

        EnsureStorageDirectoryExists();

        var storageModel = SubmissionStorageMapper.ToStorageModel(submission);
        var filePath = GetSubmissionPath(submission.Id);

        await using var stream = File.Create(filePath);

        await JsonSerializer.SerializeAsync(stream, storageModel, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyCollection<Submission>> GetByAssignmentIdAsync(Guid assignmentId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID.", nameof(assignmentId));

        if (!Directory.Exists(_options.RootPath))
            return Array.Empty<Submission>();

        var reports = new List<Submission>();

        foreach (var filePath in Directory.EnumerateFiles(_options.RootPath, "*.json"))
        {
            cancellationToken.ThrowIfCancellationRequested();

            await using var stream = File.OpenRead(filePath);

            var storageModel = await JsonSerializer.DeserializeAsync<SubmissionStorageModel>(stream, cancellationToken: cancellationToken);

            if (storageModel is null)
                throw new InvalidDataException($"Submission file '{filePath}' is empty.");

            if (storageModel.AssignmentId == assignmentId)
                reports.Add(SubmissionStorageMapper.ToDomain(storageModel));
        }

        return reports.AsReadOnly();
    }
}
