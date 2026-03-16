using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IGetSitePageContentByKeyUseCase
{
    Task<SitePageContentReadModel?> ExecuteAsync(string pageKey, CancellationToken cancellationToken = default);
}
