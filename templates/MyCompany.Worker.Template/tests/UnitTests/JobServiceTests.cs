using Xunit;
using WorkerService.Application.Services;
using WorkerService.Infrastructure.Repositories;
using WorkerService.Workers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace WorkerService.Tests.UnitTests;

public class JobServiceTests
{
    [Fact]
    public async Task RunJobsAsync_ShouldProcessAllJobs()
    {
        var repo = new InMemoryRepository();
        var logger = new NullLogger<WorkerService.Application.Services.JobService>();
        var settings = Options.Create(new WorkerSettings { MaxConcurrency = 3, BatchSize = 50 });
        var jobService = new JobService(repo, logger, settings);
        await jobService.RunJobsAsync(default);

        // Verify all items were processed
        var remaining = await repo.GetPendingItemsAsync(50, default);
        Assert.Empty(remaining);
    }
}
