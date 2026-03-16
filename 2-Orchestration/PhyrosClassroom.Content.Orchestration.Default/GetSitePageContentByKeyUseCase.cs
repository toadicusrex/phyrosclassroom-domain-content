using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class GetSitePageContentByKeyUseCase(ISitePageContentStore store) : IGetSitePageContentByKeyUseCase
{
    public async Task<SitePageContentReadModel?> ExecuteAsync(string pageKey, CancellationToken cancellationToken = default)
    {
        var normalizedKey = (pageKey ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedKey))
        {
            return null;
        }

        return await store.GetByPageKeyAsync(normalizedKey, cancellationToken)
            ?? SitePageContentDefaults.Get(normalizedKey);
    }
}
