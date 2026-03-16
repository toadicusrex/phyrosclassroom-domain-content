using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public interface IGetContentReadModelBySubjectIdUseCase
{
    Task<ContentReadModel?> ExecuteAsync(string subjectId, CancellationToken cancellationToken = default);
}
