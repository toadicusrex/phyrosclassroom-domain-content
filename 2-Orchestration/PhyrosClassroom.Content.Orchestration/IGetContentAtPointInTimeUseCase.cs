using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IGetContentAtPointInTimeUseCase
{
    Task<ContentAggregate?> ExecuteAsync(Guid contentId, DateTimeOffset pointInTimeUtc, CancellationToken cancellationToken = default);
}
