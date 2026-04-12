using WorkerService.Shared.Helpers;
using Xunit;

namespace WorkerService.Tests.UnitTests;

public class RetryHelperTests
{
    [Fact]
    public async Task ExecuteWithRetryAsync_ShouldSucceedOnFirstAttempt()
    {
        var callCount = 0;

        var result = await RetryHelper.ExecuteWithRetryAsync(
            ct => { callCount++; return Task.FromResult(42); },
            maxRetries: 3,
            baseDelayMs: 10,
            CancellationToken.None);

        Assert.Equal(42, result);
        Assert.Equal(1, callCount);
    }

    [Fact]
    public async Task ExecuteWithRetryAsync_ShouldRetryOnFailure()
    {
        var callCount = 0;

        var result = await RetryHelper.ExecuteWithRetryAsync(
            ct =>
            {
                callCount++;
                if (callCount < 3) throw new InvalidOperationException("Transient failure");
                return Task.FromResult("success");
            },
            maxRetries: 3,
            baseDelayMs: 10,
            CancellationToken.None);

        Assert.Equal("success", result);
        Assert.Equal(3, callCount);
    }

    [Fact]
    public async Task ExecuteWithRetryAsync_ShouldThrowAfterMaxRetries()
    {
        var callCount = 0;

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            RetryHelper.ExecuteWithRetryAsync<int>(
                ct =>
                {
                    callCount++;
                    throw new InvalidOperationException("Persistent failure");
                },
                maxRetries: 2,
                baseDelayMs: 10,
                CancellationToken.None));

        Assert.Equal(3, callCount); // 1 initial + 2 retries
    }

    [Fact]
    public async Task ExecuteWithRetryAsync_ShouldInvokeOnRetryCallback()
    {
        var retryAttempts = new List<int>();

        await RetryHelper.ExecuteWithRetryAsync(
            ct =>
            {
                if (retryAttempts.Count < 2) throw new InvalidOperationException("Fail");
                return Task.FromResult(true);
            },
            maxRetries: 3,
            baseDelayMs: 10,
            CancellationToken.None,
            onRetry: (ex, attempt) => retryAttempts.Add(attempt));

        Assert.Equal(new[] { 1, 2 }, retryAttempts);
    }

    [Fact]
    public async Task ExecuteWithRetryAsync_ShouldNotRetryOnCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            RetryHelper.ExecuteWithRetryAsync(
                ct =>
                {
                    ct.ThrowIfCancellationRequested();
                    return Task.FromResult(0);
                },
                maxRetries: 3,
                baseDelayMs: 10,
                cts.Token));
    }
}
