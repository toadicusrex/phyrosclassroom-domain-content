using Microsoft.Extensions.Options;
using PhyrosClassroom.Content.Infrastructure.Persistence.Default;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Infrastructure.Persistence.Default.Tests;

public sealed class FileContentReadModelStoreTests
{
    [Fact]
    public async Task UpsertAsync_PersistsAndReturnsContent()
    {
        var basePath = Path.Combine(
            Path.GetTempPath(),
            "phyrosclassroom-content-infrastructure-tests",
            Guid.NewGuid().ToString("N"));

        var store = new FileContentReadModelStore(
            Options.Create(new ContentStorageOptions
            {
                BasePath = basePath,
            }));

        var content = new ContentReadModel(
            Guid.NewGuid(),
            "AB-20260228083045",
            "Alice",
            "Bennett",
            new DateTimeOffset(2026, 2, 28, 8, 30, 45, TimeSpan.Zero),
            "registrations:default",
            "registration-123:child:0",
            new DateOnly(2012, 4, 16),
            "6",
            "Sarah Bennett",
            "sarah@example.com",
            false,
            null,
            false,
            [],
            []);

        await store.UpsertAsync(content);
        var loadedContent = await store.GetByIdAsync(content.ContentId);

        Assert.NotNull(loadedContent);
        Assert.Equal(content.ContentCode, loadedContent!.ContentCode);
    }
}
