using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class GetContentReadModelBySubjectIdUseCase(IContentReadModelStore readModelStore) : IGetContentReadModelBySubjectIdUseCase
{
    private const string SourceSystem = "identity-subject";

    public Task<ContentReadModel?> ExecuteAsync(string subjectId, CancellationToken cancellationToken = default)
    {
        return readModelStore.GetBySourceReferenceAsync(SourceSystem, subjectId.Trim(), cancellationToken);
    }
}
