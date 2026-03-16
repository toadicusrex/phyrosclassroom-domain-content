using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IGetContentByIdUseCase
{
    Task<ContentAggregate?> ExecuteAsync(Guid contentId, CancellationToken cancellationToken = default);
}
