using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IListContentUseCase
{
    Task<IReadOnlyList<ContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default);
}
