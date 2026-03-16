using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class GetContentByIdUseCase(
    IContentEventStore eventStore,
    IContentHydratedModelCache hydratedModelCache) : IGetContentByIdUseCase
{
    public async Task<ContentAggregate?> ExecuteAsync(Guid contentId, CancellationToken cancellationToken = default)
    {
        var cachedContent = await hydratedModelCache.GetAsync(contentId, cancellationToken);
        if (cachedContent is not null)
        {
            return cachedContent;
        }

        var eventHistory = await eventStore.GetByIdAsync(contentId, cancellationToken);
        var content = ContentAggregate.Rehydrate(eventHistory);

        if (content is not null)
        {
            await hydratedModelCache.SetAsync(content, cancellationToken);
        }

        return content;
    }
}
