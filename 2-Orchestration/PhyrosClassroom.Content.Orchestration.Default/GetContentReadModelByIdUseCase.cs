using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class GetContentReadModelByIdUseCase(IContentReadModelStore readModelStore) : IGetContentReadModelByIdUseCase
{
    public Task<ContentReadModel?> ExecuteAsync(Guid contentId, CancellationToken cancellationToken = default)
    {
        return readModelStore.GetByIdAsync(contentId, cancellationToken);
    }
}
