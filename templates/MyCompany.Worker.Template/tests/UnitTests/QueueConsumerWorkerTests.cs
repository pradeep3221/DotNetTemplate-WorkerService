#if (UseQueueConsumer)
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using WorkerService.Application.Interfaces;
using WorkerService.Infrastructure.Queue;
using WorkerService.Workers;
using Xunit;

namespace WorkerService.Tests.UnitTests;

public class QueueConsumerWorkerTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldProcessQueuedWorkItem()
    {
        // Arrange
        var queue = new BackgroundTaskQueue(capacity: 10);
        var executed = false;

        await queue.EnqueueAsync(async (sp, ct) =>
        {
            executed = true;
            await Task.CompletedTask;
        });

        var services = new ServiceCollection();
        services.AddLogging();
        var sp = services.BuildServiceProvider();

        var worker = new QueueConsumerWorker(
            NullLogger<QueueConsumerWorker>.Instance,
            queue,
            sp.GetRequiredService<IServiceScopeFactory>());

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

        // Act
        await worker.StartAsync(cts.Token);
        await Task.Delay(500);
        cts.Cancel();
        await worker.StopAsync(CancellationToken.None);

        // Assert
        Assert.True(executed);
        Assert.Equal(0, queue.Count);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldProcessMultipleWorkItems()
    {
        // Arrange
        var queue = new BackgroundTaskQueue(capacity: 10);
        var counter = 0;

        await queue.EnqueueAsync(async (sp, ct) => { Interlocked.Increment(ref counter); await Task.CompletedTask; });
        await queue.EnqueueAsync(async (sp, ct) => { Interlocked.Increment(ref counter); await Task.CompletedTask; });
        await queue.EnqueueAsync(async (sp, ct) => { Interlocked.Increment(ref counter); await Task.CompletedTask; });

        var services = new ServiceCollection();
        services.AddLogging();
        var sp = services.BuildServiceProvider();

        var worker = new QueueConsumerWorker(
            NullLogger<QueueConsumerWorker>.Instance,
            queue,
            sp.GetRequiredService<IServiceScopeFactory>());

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

        // Act
        await worker.StartAsync(cts.Token);
        await Task.Delay(1000);
        cts.Cancel();
        await worker.StopAsync(CancellationToken.None);

        // Assert
        Assert.Equal(3, counter);
    }
}
#endif
