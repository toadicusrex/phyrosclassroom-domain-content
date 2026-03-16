using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IRegisterContentUseCase
{
    Task<ContentAggregate> ExecuteAsync(RegisterContentRequest request, CancellationToken cancellationToken = default);
}
