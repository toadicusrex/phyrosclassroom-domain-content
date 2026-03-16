using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class ListSitePageContentUseCase(ISitePageContentStore store) : IListSitePageContentUseCase
{
    public async Task<IReadOnlyList<SitePageContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var pages = (await store.ListAsync(cancellationToken)).ToList();
        if (pages.All(page => !string.Equals(page.PageKey, "home", StringComparison.OrdinalIgnoreCase)))
        {
            pages.Insert(0, SitePageContentDefaults.Get("home"));
        }

        return pages
            .OrderBy(page => page.PageKey, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
