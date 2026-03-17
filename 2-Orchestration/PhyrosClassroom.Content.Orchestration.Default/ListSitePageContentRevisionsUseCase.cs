using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class ListSitePageContentRevisionsUseCase(ISitePageContentStore store) : IListSitePageContentRevisionsUseCase
{
    public Task<IReadOnlyList<SitePageContentRevisionReadModel>> ExecuteAsync(string pageKey, CancellationToken cancellationToken = default) =>
        store.ListRevisionsAsync(pageKey, cancellationToken);
}
