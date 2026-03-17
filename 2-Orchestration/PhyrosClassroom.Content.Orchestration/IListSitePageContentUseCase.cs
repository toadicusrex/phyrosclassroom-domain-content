using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IListSitePageContentUseCase
{
    Task<IReadOnlyList<SitePageContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default);
}

public interface IListContentReviewQueueUseCase
{
    Task<IReadOnlyList<SitePageContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default);
}
