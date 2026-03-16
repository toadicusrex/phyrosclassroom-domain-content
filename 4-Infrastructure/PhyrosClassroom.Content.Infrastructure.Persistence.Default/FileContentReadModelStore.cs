using System.Text.Json;
using Microsoft.Extensions.Options;
using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence.Default;

public sealed class FileContentReadModelStore(IOptions<ContentStorageOptions> options) : IContentReadModelStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    private static readonly SemaphoreSlim Gate = new(1, 1);

    public async Task UpsertAsync(ContentReadModel content, CancellationToken cancellationToken = default)
    {
        var filePath = GetReadModelsPath(options.Value.BasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        await Gate.WaitAsync(cancellationToken);
        try
        {
            var contents = await ReadInternalAsync(filePath, cancellationToken);
            contents[content.ContentId] = content;

            await using var stream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(
                stream,
                contents.Values.OrderBy(item => item.ContentCode).ToList(),
                SerializerOptions,
                cancellationToken);
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<ContentReadModel?> GetByIdAsync(Guid contentId, CancellationToken cancellationToken = default)
    {
        var filePath = GetReadModelsPath(options.Value.BasePath);

        await Gate.WaitAsync(cancellationToken);
        try
        {
            var contents = await ReadInternalAsync(filePath, cancellationToken);
            return contents.TryGetValue(contentId, out var content) ? content : null;
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<ContentReadModel?> GetBySourceReferenceAsync(string sourceSystem, string sourceReference, CancellationToken cancellationToken = default)
    {
        var filePath = GetReadModelsPath(options.Value.BasePath);

        await Gate.WaitAsync(cancellationToken);
        try
        {
            return (await ReadInternalAsync(filePath, cancellationToken))
                .Values
                .FirstOrDefault(item =>
                    string.Equals(item.SourceSystem, sourceSystem, StringComparison.Ordinal) &&
                    string.Equals(item.SourceReference, sourceReference, StringComparison.Ordinal));
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<IReadOnlyList<ContentReadModel>> ListAsync(CancellationToken cancellationToken = default)
    {
        var filePath = GetReadModelsPath(options.Value.BasePath);

        await Gate.WaitAsync(cancellationToken);
        try
        {
            return (await ReadInternalAsync(filePath, cancellationToken))
                .Values
                .OrderBy(item => item.ContentCode)
                .ToList();
        }
        finally
        {
            Gate.Release();
        }
    }

    private static string GetReadModelsPath(string basePath)
    {
        return Path.Combine(basePath, "content", "read-models.json");
    }

    private static async Task<Dictionary<Guid, ContentReadModel>> ReadInternalAsync(string filePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(filePath);
        var contents = await JsonSerializer.DeserializeAsync<List<ContentReadModel>>(stream, SerializerOptions, cancellationToken);
        return (contents ?? []).ToDictionary(item => item.ContentId);
    }
}
