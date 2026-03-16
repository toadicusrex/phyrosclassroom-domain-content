using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IGetContentReadModelByIdUseCase
{
    Task<ContentReadModel?> ExecuteAsync(Guid contentId, CancellationToken cancellationToken = default);
}
