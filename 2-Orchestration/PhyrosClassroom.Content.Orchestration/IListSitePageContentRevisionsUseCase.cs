using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IListSitePageContentRevisionsUseCase
{
    Task<IReadOnlyList<SitePageContentRevisionReadModel>> ExecuteAsync(string pageKey, CancellationToken cancellationToken = default);
}
