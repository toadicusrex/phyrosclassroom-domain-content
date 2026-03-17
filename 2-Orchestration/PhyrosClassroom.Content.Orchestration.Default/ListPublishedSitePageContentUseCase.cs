using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class ListPublishedSitePageContentUseCase(ISitePageContentStore store) : IListPublishedSitePageContentUseCase
{
    public async Task<IReadOnlyList<SitePageContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var pages = (await store.ListPublishedAsync(cancellationToken)).ToList();
        if (pages.All(page => !string.Equals(page.PageKey, "home", StringComparison.OrdinalIgnoreCase)))
        {
            pages.Insert(0, SitePageContentDefaults.Get("home"));
        }

        return pages
            .OrderBy(page => page.PageKey, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
