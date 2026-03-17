using System.Text.Json;
using Microsoft.Extensions.Options;
using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence.Default;

public sealed class FileSitePageContentStore(IOptions<ContentStorageOptions> options) : ISitePageContentStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
    };

    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<SitePageContentReadModel?> GetByPageKeyAsync(string pageKey, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            var pages = await ReadInternalAsync(GetFilePath(options.Value.BasePath), cancellationToken);
            return pages.TryGetValue(NormalizeKey(pageKey), out var page) ? page : null;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<SitePageContentReadModel>> ListAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            var pages = await ReadInternalAsync(GetFilePath(options.Value.BasePath), cancellationToken);
            return pages.Values.OrderBy(page => page.PageKey, StringComparer.OrdinalIgnoreCase).ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<SitePageContentReadModel>> ListPublishedAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            var pages = await ReadInternalAsync(GetFilePath(options.Value.BasePath), cancellationToken);
            return pages.Values
                .Where(page => page.Published)
                .OrderBy(page => page.PageKey, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<SitePageContentRevisionReadModel>> ListRevisionsAsync(string pageKey, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            return await ReadRevisionsInternalAsync(GetRevisionsFilePath(options.Value.BasePath), NormalizeKey(pageKey), cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<SitePageContentReadModel> SaveAsync(SitePageContentReadModel page, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            var filePath = GetFilePath(options.Value.BasePath);
            var revisionsFilePath = GetRevisionsFilePath(options.Value.BasePath);
            var pages = await ReadInternalAsync(filePath, cancellationToken);
            var normalizedKey = NormalizeKey(page.PageKey);
            var normalizedPage = page with { PageKey = normalizedKey };
            pages[normalizedKey] = normalizedPage;
            var revisions = await ReadAllRevisionsInternalAsync(revisionsFilePath, cancellationToken);
            var pageRevisions = revisions.TryGetValue(normalizedKey, out var existingRevisions)
                ? existingRevisions.ToList()
                : [];
            var nextRevisionNumber = pageRevisions.Count + 1;
            pageRevisions.Add(new SitePageContentRevisionReadModel(
                normalizedKey,
                nextRevisionNumber,
                normalizedPage.RoutePath,
                normalizedPage.Title,
                normalizedPage.Summary,
                normalizedPage.JsonPayload,
                normalizedPage.Published,
                normalizedPage.PublishedAtUtc,
                normalizedPage.PublishedByUserId,
                normalizedPage.RequiresReview,
                normalizedPage.ReviewNotes,
                normalizedPage.UpdatedAtUtc,
                normalizedPage.UpdatedByUserId));
            revisions[normalizedKey] = pageRevisions;

            var directoryPath = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            await using var stream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(
                stream,
                pages.Values.OrderBy(item => item.PageKey, StringComparer.OrdinalIgnoreCase).ToList(),
                SerializerOptions,
                cancellationToken);

            await using var revisionsStream = File.Create(revisionsFilePath);
            await JsonSerializer.SerializeAsync(
                revisionsStream,
                revisions
                    .OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
                    .SelectMany(item => item.Value.OrderByDescending(revision => revision.RevisionNumber))
                    .ToList(),
                SerializerOptions,
                cancellationToken);

            return normalizedPage;
        }
        finally
        {
            _lock.Release();
        }
    }

    private static string GetFilePath(string basePath) => Path.Combine(basePath, "content", "site-pages.json");

    private static string GetRevisionsFilePath(string basePath) => Path.Combine(basePath, "content", "site-page-revisions.json");

    private static string NormalizeKey(string pageKey) => (pageKey ?? string.Empty).Trim().ToLowerInvariant();

    private static async Task<Dictionary<string, SitePageContentReadModel>> ReadInternalAsync(string filePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(filePath);
        var items = await JsonSerializer.DeserializeAsync<List<SitePageContentReadModel>>(stream, SerializerOptions, cancellationToken) ?? [];
        return items.ToDictionary(item => NormalizeKey(item.PageKey), item => item, StringComparer.OrdinalIgnoreCase);
    }

    private static async Task<IReadOnlyList<SitePageContentRevisionReadModel>> ReadRevisionsInternalAsync(string filePath, string normalizedPageKey, CancellationToken cancellationToken)
    {
        var revisions = await ReadAllRevisionsInternalAsync(filePath, cancellationToken);
        return revisions.TryGetValue(normalizedPageKey, out var pageRevisions)
            ? pageRevisions.OrderByDescending(revision => revision.RevisionNumber).ToList()
            : [];
    }

    private static async Task<Dictionary<string, List<SitePageContentRevisionReadModel>>> ReadAllRevisionsInternalAsync(string filePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(filePath);
        var revisions = await JsonSerializer.DeserializeAsync<List<SitePageContentRevisionReadModel>>(stream, SerializerOptions, cancellationToken) ?? [];
        return revisions
            .GroupBy(revision => NormalizeKey(revision.PageKey), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.OrderBy(revision => revision.RevisionNumber).ToList(),
                StringComparer.OrdinalIgnoreCase);
    }
}
