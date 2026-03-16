using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class GetContentEventHistoryUseCase(IContentEventStore eventStore) : IGetContentEventHistoryUseCase
{
    public Task<IReadOnlyList<ContentEventRecord>> ExecuteAsync(Guid contentId, CancellationToken cancellationToken = default)
    {
        return eventStore.GetByIdAsync(contentId, cancellationToken);
    }
}
