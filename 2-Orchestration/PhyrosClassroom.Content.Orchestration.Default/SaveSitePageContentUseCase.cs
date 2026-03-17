using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class SaveSitePageContentUseCase(ISitePageContentStore store) : ISaveSitePageContentUseCase
{
    public async Task<SitePageContentReadModel> ExecuteAsync(SaveSitePageContentRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await store.GetByPageKeyAsync((request.PageKey ?? string.Empty).Trim().ToLowerInvariant(), cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var normalizedUpdatedBy = string.IsNullOrWhiteSpace(request.UpdatedByUserId) ? "unknown" : request.UpdatedByUserId.Trim();
        var page = new SitePageContentReadModel(
            (request.PageKey ?? string.Empty).Trim().ToLowerInvariant(),
            string.IsNullOrWhiteSpace(request.RoutePath) ? "/" : request.RoutePath.Trim(),
            string.IsNullOrWhiteSpace(request.Title) ? (request.PageKey ?? string.Empty).Trim() : request.Title.Trim(),
            string.IsNullOrWhiteSpace(request.Summary) ? string.Empty : request.Summary.Trim(),
            string.IsNullOrWhiteSpace(request.JsonPayload) ? "{}" : request.JsonPayload.Trim(),
            request.Published,
            request.Published ? existing?.PublishedAtUtc ?? now : null,
            request.Published ? existing?.PublishedByUserId ?? normalizedUpdatedBy : null,
            request.RequiresReview && !request.Published,
            string.IsNullOrWhiteSpace(request.ReviewNotes) ? null : request.ReviewNotes.Trim(),
            now,
            normalizedUpdatedBy);

        return await store.SaveAsync(page, cancellationToken);
    }
}
