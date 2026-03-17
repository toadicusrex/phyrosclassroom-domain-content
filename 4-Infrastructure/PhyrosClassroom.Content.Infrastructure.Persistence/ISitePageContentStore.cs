using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence;

public interface ISitePageContentStore
{
    Task<SitePageContentReadModel?> GetByPageKeyAsync(string pageKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SitePageContentReadModel>> ListAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SitePageContentReadModel>> ListPublishedAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SitePageContentRevisionReadModel>> ListRevisionsAsync(string pageKey, CancellationToken cancellationToken = default);

    Task<SitePageContentReadModel> SaveAsync(SitePageContentReadModel page, CancellationToken cancellationToken = default);
}
