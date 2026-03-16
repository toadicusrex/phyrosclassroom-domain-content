using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence.Default;

public sealed class InMemoryContentHydratedModelCache : IContentHydratedModelCache
{
    private readonly Dictionary<Guid, ContentAggregate> _content = [];
    private readonly object _gate = new();

    public Task<ContentAggregate?> GetAsync(Guid contentId, CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            _content.TryGetValue(contentId, out var content);
            return Task.FromResult(content);
        }
    }

    public Task SetAsync(ContentAggregate content, CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            _content[content.ContentId] = content;
        }

        return Task.CompletedTask;
    }
}
