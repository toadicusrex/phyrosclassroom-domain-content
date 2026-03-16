using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IGetContentEventHistoryUseCase
{
    Task<IReadOnlyList<ContentEventRecord>> ExecuteAsync(Guid contentId, CancellationToken cancellationToken = default);
}
