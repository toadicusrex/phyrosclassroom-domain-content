using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IUpdateContentProfileUseCase
{
    Task<ContentAggregate> ExecuteAsync(UpdateContentProfileRequest request, CancellationToken cancellationToken = default);
}
