using Xunit;
using WorkerService.Infrastructure.Input;
using WorkerService.Infrastructure.Output;

namespace WorkerService.Tests.IntegrationTests;

public class InputOutputIntegrationTests
{
    [Fact]
    public async Task InMemoryInputSource_ShouldReturnSeededData()
    {
        var inputSource = new InMemoryInputSource();
        var items = (await inputSource.ReadBatchAsync(50, default)).ToList();
        Assert.Equal(2, items.Count);
        Assert.All(items, item => Assert.False(item.IsProcessed));
    }

    [Fact]
    public async Task InMemoryOutputSink_ShouldMarkItemProcessed()
    {
        var inputSource = new InMemoryInputSource();
        var outputSink = new InMemoryOutputSink();
        var items = (await inputSource.ReadBatchAsync(50, default)).ToList();
        var first = items.First();

        await outputSink.WriteAsync(first, default);

        // Since InMemoryOutputSink sets IsProcessed=true on the same reference,
        // the input source should no longer return that item.
        var remaining = (await inputSource.ReadBatchAsync(50, default)).ToList();
        Assert.DoesNotContain(remaining, x => x.Id == first.Id);
    }
}
