using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class SaveSitePageContentUseCase(ISitePageContentStore store) : ISaveSitePageContentUseCase
{
    public async Task<SitePageContentReadModel> ExecuteAsync(SaveSitePageContentRequest request, CancellationToken cancellationToken = default)
    {
        var page = new SitePageContentReadModel(
            (request.PageKey ?? string.Empty).Trim().ToLowerInvariant(),
            string.IsNullOrWhiteSpace(request.RoutePath) ? "/" : request.RoutePath.Trim(),
            string.IsNullOrWhiteSpace(request.JsonPayload) ? "{}" : request.JsonPayload.Trim(),
            request.Published,
            DateTimeOffset.UtcNow,
            string.IsNullOrWhiteSpace(request.UpdatedByUserId) ? "unknown" : request.UpdatedByUserId.Trim());

        return await store.SaveAsync(page, cancellationToken);
    }
}
