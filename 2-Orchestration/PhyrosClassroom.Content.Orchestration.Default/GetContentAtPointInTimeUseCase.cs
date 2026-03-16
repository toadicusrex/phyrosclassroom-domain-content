using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class GetContentAtPointInTimeUseCase(IContentEventStore eventStore) : IGetContentAtPointInTimeUseCase
{
    public async Task<ContentAggregate?> ExecuteAsync(
        Guid contentId,
        DateTimeOffset pointInTimeUtc,
        CancellationToken cancellationToken = default)
    {
        var eventHistory = await eventStore.GetByIdAsync(contentId, cancellationToken);
        return ContentAggregate.RehydrateAt(eventHistory, pointInTimeUtc);
    }
}
