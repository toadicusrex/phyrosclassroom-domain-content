using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class ListContentReviewQueueUseCase(ISitePageContentStore store) : IListContentReviewQueueUseCase
{
    public async Task<IReadOnlyList<SitePageContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return (await store.ListAsync(cancellationToken))
            .Where(page => page.RequiresReview || !page.Published)
            .OrderByDescending(page => page.RequiresReview)
            .ThenBy(page => page.PageKey, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
