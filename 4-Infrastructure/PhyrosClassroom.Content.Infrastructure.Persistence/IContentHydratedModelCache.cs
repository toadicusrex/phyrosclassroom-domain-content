using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence;

public interface IContentHydratedModelCache
{
    Task<ContentAggregate?> GetAsync(Guid contentId, CancellationToken cancellationToken = default);

    Task SetAsync(ContentAggregate content, CancellationToken cancellationToken = default);
}
