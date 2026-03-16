using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class ListContentUseCase(IContentReadModelStore readModelStore) : IListContentUseCase
{
    public Task<IReadOnlyList<ContentReadModel>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return readModelStore.ListAsync(cancellationToken);
    }
}
