using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Models.Tests;

public sealed class ContentAggregateTests
{
    [Fact]
    public void Register_CreatesInitialEventAndReadModel()
    {
        var contentId = Guid.NewGuid();
        var occurredUtc = new DateTimeOffset(2026, 2, 28, 8, 0, 0, TimeSpan.Zero);

        var aggregate = ContentAggregate.Register(
            contentId,
            "AB-20260228080000",
            "Alice",
            "Bennett",
            occurredUtc);

        var readModel = aggregate.ToReadModel();

        Assert.Equal(contentId, aggregate.ContentId);
        Assert.Single(aggregate.Events);
        Assert.Equal("ContentRegistered", aggregate.Events[0].EventType);
        Assert.Equal("Alice", readModel.GivenName);
        Assert.Equal("Bennett", readModel.FamilyName);
        Assert.Equal(occurredUtc, readModel.RegisteredAtUtc);
    }

    [Fact]
    public void RehydrateAt_ReturnsNull_WhenNoEventsExistBeforePointInTime()
    {
        var eventHistory = new[]
        {
            new ContentEventRecord(
                Guid.NewGuid(),
                "ContentRegistered",
                new DateTimeOffset(2026, 2, 28, 10, 0, 0, TimeSpan.Zero),
                "AB-20260228100000",
                "Alice",
                "Bennett"),
        };

        var aggregate = ContentAggregate.RehydrateAt(
            eventHistory,
            new DateTimeOffset(2026, 2, 28, 9, 0, 0, TimeSpan.Zero));

        Assert.Null(aggregate);
    }
}
