using Xunit;
using WorkerService.Infrastructure.Queue;

namespace WorkerService.Tests.UnitTests;

public class BackgroundTaskQueueTests
{
    [Fact]
    public async Task EnqueueDequeue_ShouldReturnSameWorkItem()
    {
        var queue = new BackgroundTaskQueue(capacity: 10);
        var executed = false;

        await queue.EnqueueAsync(async (sp, ct) =>
        {
            executed = true;
            await Task.CompletedTask;
        });

        var workItem = await queue.DequeueAsync(CancellationToken.None);
        await workItem(null!, CancellationToken.None);

        Assert.True(executed);
    }

    [Fact]
    public async Task Count_ShouldReflectQueuedItems()
    {
        var queue = new BackgroundTaskQueue(capacity: 10);

        await queue.EnqueueAsync(async (sp, ct) => await Task.CompletedTask);
        await queue.EnqueueAsync(async (sp, ct) => await Task.CompletedTask);

        Assert.Equal(2, queue.Count);

        await queue.DequeueAsync(CancellationToken.None);
        Assert.Equal(1, queue.Count);
    }
}
