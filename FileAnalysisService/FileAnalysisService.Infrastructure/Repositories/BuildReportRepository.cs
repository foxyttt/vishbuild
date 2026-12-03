using FileAnalysisService.Infrastructure.Mappers;
using FileAnalysisService.Infrastructure.StorageModels;
using FileAnalysisService.Models.Entities;
using FileAnalysisService.UseCases.Interfaces;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace FileAnalysisService.Infrastructure.Repositories;

internal sealed class BuildReportRepository : IBuildReportRepository
{
    private readonly BuildReportStorageOptions _options;

    public BuildReportRepository(IOptions<BuildReportStorageOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
    }

    private string GetReportPath(Guid reportId) => Path.Combine(_options.RootPath, $"{reportId}.json");

    private void EnsureStorageDirectoryExists()
    {
        Directory.CreateDirectory(_options.RootPath);
    }

    public async Task SaveAsync(BuildReport report, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);

        EnsureStorageDirectoryExists();

        var storageModel = BuildReportStorageMapper.ToStorageModel(report);
        var filePath = GetReportPath(report.Id);

        await using var stream = File.Create(filePath);

        await JsonSerializer.SerializeAsync(stream, storageModel, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyCollection<BuildReport>> GetByAssignmentIdAsync(Guid assignmentId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (assignmentId == Guid.Empty)
            throw new ArgumentException("Invalid assignment ID.", nameof(assignmentId));

        if (!Directory.Exists(_options.RootPath))
            return Array.Empty<BuildReport>();

        var reports = new List<BuildReport>();

        foreach (var filePath in Directory.EnumerateFiles(_options.RootPath, "*.json"))
        {
            cancellationToken.ThrowIfCancellationRequested();

            await using var stream = File.OpenRead(filePath);

            var storageModel = await JsonSerializer.DeserializeAsync<BuildReportStorageModel>(stream, cancellationToken: cancellationToken);

            if (storageModel is null)
                throw new InvalidDataException($"Build report file '{filePath}' is empty.");

            if (storageModel.AssignmentId == assignmentId)
                reports.Add(BuildReportStorageMapper.ToDomain(storageModel));
        }

        return reports.AsReadOnly();
    }
}
