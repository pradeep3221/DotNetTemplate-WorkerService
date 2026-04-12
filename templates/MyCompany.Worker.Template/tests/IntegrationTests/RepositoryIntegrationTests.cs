using Xunit;
using WorkerService.Infrastructure.Repositories;

namespace WorkerService.Tests.IntegrationTests;

public class RepositoryIntegrationTests
{
    [Fact]
    public async Task MarkAsProcessedAsync_ShouldUpdateEntity()
    {
        var repo = new InMemoryRepository();
        var items = await repo.GetPendingItemsAsync(50, default);
        var first = items.FirstOrDefault();
        Assert.NotNull(first);
        await repo.MarkAsProcessedAsync(first.Id, default);
        var updated = await repo.GetPendingItemsAsync(50, default);
        Assert.DoesNotContain(updated, x => x.Id == first.Id);
    }
}
