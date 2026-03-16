using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence;

public interface IContentEventStore
{
    Task AppendAsync(Guid contentId, IReadOnlyList<ContentEventRecord> events, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ContentEventRecord>> GetByIdAsync(Guid contentId, CancellationToken cancellationToken = default);
}
