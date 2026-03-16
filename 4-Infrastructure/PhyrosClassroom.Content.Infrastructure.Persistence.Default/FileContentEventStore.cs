using System.Text.Json;
using Microsoft.Extensions.Options;
using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence.Default;

public sealed class FileContentEventStore(IOptions<ContentStorageOptions> options) : IContentEventStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    private static readonly SemaphoreSlim Gate = new(1, 1);

    public async Task AppendAsync(
        Guid contentId,
        IReadOnlyList<ContentEventRecord> events,
        CancellationToken cancellationToken = default)
    {
        var filePath = GetEventsPath(options.Value.BasePath, contentId);
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        await Gate.WaitAsync(cancellationToken);
        try
        {
            var existingEvents = await ReadInternalAsync(filePath, cancellationToken);
            existingEvents.AddRange(events);

            await using var stream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(stream, existingEvents, SerializerOptions, cancellationToken);
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<IReadOnlyList<ContentEventRecord>> GetByIdAsync(Guid contentId, CancellationToken cancellationToken = default)
    {
        var filePath = GetEventsPath(options.Value.BasePath, contentId);

        await Gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadInternalAsync(filePath, cancellationToken);
        }
        finally
        {
            Gate.Release();
        }
    }

    private static string GetEventsPath(string basePath, Guid contentId)
    {
        return Path.Combine(basePath, "content", "events", $"{contentId:N}.json");
    }

    private static async Task<List<ContentEventRecord>> ReadInternalAsync(string filePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(filePath);
        var events = await JsonSerializer.DeserializeAsync<List<ContentEventRecord>>(stream, SerializerOptions, cancellationToken);
        return events ?? [];
    }
}
