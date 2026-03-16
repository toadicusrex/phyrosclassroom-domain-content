using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface ISaveSitePageContentUseCase
{
    Task<SitePageContentReadModel> ExecuteAsync(SaveSitePageContentRequest request, CancellationToken cancellationToken = default);
}
