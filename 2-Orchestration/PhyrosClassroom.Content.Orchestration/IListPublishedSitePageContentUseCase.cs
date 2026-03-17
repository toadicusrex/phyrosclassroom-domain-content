using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IListPublishedSitePageContentUseCase
{
    Task<IReadOnlyList<SitePageContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default);
}
