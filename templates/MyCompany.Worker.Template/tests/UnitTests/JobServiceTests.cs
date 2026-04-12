using Xunit;
using WorkerService.Application.Services;
using WorkerService.Infrastructure.Input;
using WorkerService.Infrastructure.Output;
using WorkerService.Workers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace WorkerService.Tests.UnitTests;

public class JobServiceTests
{
    [Fact]
    public async Task RunJobsAsync_ShouldProcessAllJobs()
    {
        var inputSource = new InMemoryInputSource();
        var outputSink = new InMemoryOutputSink();
        var logger = new NullLogger<WorkerService.Application.Services.JobService>();
        var settings = Options.Create(new WorkerSettings { MaxConcurrency = 3, BatchSize = 50 });
        var jobService = new JobService(inputSource, outputSink, logger, settings);
        await jobService.RunJobsAsync(default);

        // Verify all items were processed (InMemoryOutputSink marks IsProcessed=true on same references)
        var remaining = await inputSource.ReadBatchAsync(50, default);
        Assert.Empty(remaining);
    }
}
