using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IReviewSitePageContentUseCase
{
    Task<SitePageContentReadModel> ExecuteAsync(ReviewSitePageContentRequest request, CancellationToken cancellationToken = default);
}
