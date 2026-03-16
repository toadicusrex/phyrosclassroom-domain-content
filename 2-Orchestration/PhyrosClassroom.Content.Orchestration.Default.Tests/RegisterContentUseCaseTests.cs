using PhyrosClassroom.Content.Engines;
using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;
using PhyrosClassroom.Content.Orchestration;
using PhyrosClassroom.Content.Orchestration.Default;

namespace PhyrosClassroom.Content.Orchestration.Default.Tests;

public sealed class RegisterContentUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_PersistsContentAndHydratesCache()
    {
        var eventStore = new FakeContentEventStore();
        var readModelStore = new FakeContentReadModelStore();
        var hydratedModelCache = new FakeContentHydratedModelCache();
        var useCase = new RegisterContentUseCase(
            new StubContentCodeGenerator(),
            eventStore,
            readModelStore,
            hydratedModelCache);

        var content = await useCase.ExecuteAsync(
            new RegisterContentRequest("Alice", "Bennett"));

        var storedEvents = await eventStore.GetByIdAsync(content.ContentId);
        var storedReadModel = await readModelStore.GetByIdAsync(content.ContentId);
        var cachedContent = await hydratedModelCache.GetAsync(content.ContentId);

        Assert.Single(storedEvents);
        Assert.NotNull(storedReadModel);
        Assert.NotNull(cachedContent);
        Assert.Equal("AB-REFERENCE", content.ContentCode);
        Assert.Equal("Alice", storedReadModel!.GivenName);
    }

    [Fact]
    public async Task ExecuteAsync_RehydratesFromCacheBeforeReadingEventStore()
    {
        var cachedContent = ContentAggregate.Register(
            Guid.NewGuid(),
            "AB-REFERENCE",
            "Alice",
            "Bennett",
            new DateTimeOffset(2026, 2, 28, 8, 0, 0, TimeSpan.Zero));

        var eventStore = new FakeContentEventStore();
        var hydratedModelCache = new FakeContentHydratedModelCache();
        await hydratedModelCache.SetAsync(cachedContent);

        var useCase = new GetContentByIdUseCase(eventStore, hydratedModelCache);

        var content = await useCase.ExecuteAsync(cachedContent.ContentId);

        Assert.NotNull(content);
        Assert.Equal(cachedContent.ContentId, content!.ContentId);
        Assert.Equal(0, eventStore.ReadCount);
    }

    private sealed class StubContentCodeGenerator : IContentCodeGenerator
    {
        public string GenerateCode(string givenName, string familyName, DateTimeOffset occurredUtc)
        {
            return "AB-REFERENCE";
        }
    }

    private sealed class FakeContentEventStore : IContentEventStore
    {
        private readonly Dictionary<Guid, List<ContentEventRecord>> _events = [];

        public int ReadCount { get; private set; }

        public Task AppendAsync(Guid contentId, IReadOnlyList<ContentEventRecord> events, CancellationToken cancellationToken = default)
        {
            if (!_events.TryGetValue(contentId, out var eventList))
            {
                eventList = [];
                _events[contentId] = eventList;
            }

            eventList.AddRange(events);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<ContentEventRecord>> GetByIdAsync(Guid contentId, CancellationToken cancellationToken = default)
        {
            ReadCount++;
            return Task.FromResult<IReadOnlyList<ContentEventRecord>>(
                _events.TryGetValue(contentId, out var eventList) ? eventList : []);
        }
    }

    private sealed class FakeContentReadModelStore : IContentReadModelStore
    {
        private readonly Dictionary<Guid, ContentReadModel> _content = [];

        public Task UpsertAsync(ContentReadModel content, CancellationToken cancellationToken = default)
        {
            _content[content.ContentId] = content;
            return Task.CompletedTask;
        }

        public Task<ContentReadModel?> GetByIdAsync(Guid contentId, CancellationToken cancellationToken = default)
        {
            _content.TryGetValue(contentId, out var content);
            return Task.FromResult(content);
        }

        public Task<ContentReadModel?> GetBySourceReferenceAsync(string sourceSystem, string sourceReference, CancellationToken cancellationToken = default)
        {
            var content = _content.Values.FirstOrDefault(item =>
                string.Equals(item.SourceSystem, sourceSystem, StringComparison.Ordinal) &&
                string.Equals(item.SourceReference, sourceReference, StringComparison.Ordinal));
            return Task.FromResult(content);
        }

        public Task<IReadOnlyList<ContentReadModel>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<ContentReadModel>>(_content.Values.ToList());
        }
    }

    private sealed class FakeContentHydratedModelCache : IContentHydratedModelCache
    {
        private readonly Dictionary<Guid, ContentAggregate> _content = [];

        public Task<ContentAggregate?> GetAsync(Guid contentId, CancellationToken cancellationToken = default)
        {
            _content.TryGetValue(contentId, out var content);
            return Task.FromResult(content);
        }

        public Task SetAsync(ContentAggregate content, CancellationToken cancellationToken = default)
        {
            _content[content.ContentId] = content;
            return Task.CompletedTask;
        }
    }
}
