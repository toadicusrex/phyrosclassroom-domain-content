using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence;

public interface IContentReadModelStore
{
    Task UpsertAsync(ContentReadModel content, CancellationToken cancellationToken = default);

    Task<ContentReadModel?> GetByIdAsync(Guid contentId, CancellationToken cancellationToken = default);

    Task<ContentReadModel?> GetBySourceReferenceAsync(string sourceSystem, string sourceReference, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ContentReadModel>> ListAsync(CancellationToken cancellationToken = default);
}
