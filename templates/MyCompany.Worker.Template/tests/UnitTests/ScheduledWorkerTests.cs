#if (UseScheduledJobs)
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WorkerService.Application.Interfaces;
using WorkerService.Application.Services;
using WorkerService.Infrastructure.Repositories;
using WorkerService.Workers;
using Xunit;

namespace WorkerService.Tests.UnitTests;

public class ScheduledWorkerTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldProcessPendingItems()
    {
        // Arrange — share a singleton repo so we can observe side effects
        var repo = new InMemoryRepository();

        var services = new ServiceCollection();
        services.AddSingleton<IRepository>(repo);
        services.AddScoped<IJobService, JobService>();
        services.Configure<WorkerSettings>(o =>
        {
            o.IntervalSeconds = 1;
            o.MaxConcurrency = 3;
            o.BatchSize = 50;
        });
        services.AddLogging();
        var sp = services.BuildServiceProvider();

        var worker = new ScheduledWorker(
            NullLogger<ScheduledWorker>.Instance,
            sp.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new WorkerSettings { IntervalSeconds = 1, MaxConcurrency = 3 }));

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        // Act
        await worker.StartAsync(cts.Token);
        await Task.Delay(2000);
        await worker.StopAsync(CancellationToken.None);

        // Assert — items should have been processed
        var remaining = await repo.GetPendingItemsAsync(50, CancellationToken.None);
        Assert.Empty(remaining);
    }
}
#endif
