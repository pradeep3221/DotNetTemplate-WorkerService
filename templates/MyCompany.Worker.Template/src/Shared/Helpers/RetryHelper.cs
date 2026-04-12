namespace WorkerService.Shared.Helpers;

/// <summary>
/// Simple retry helper with exponential backoff and jitter.
/// For production workloads, consider replacing with Polly.
/// </summary>
public static class RetryHelper
{
    public static async Task<T> ExecuteWithRetryAsync<T>(
        Func<CancellationToken, Task<T>> action,
        int maxRetries,
        int baseDelayMs,
        CancellationToken cancellationToken,
        Action<Exception, int>? onRetry = null)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await action(cancellationToken);
            }
            catch (Exception ex) when (attempt < maxRetries && ex is not OperationCanceledException)
            {
                onRetry?.Invoke(ex, attempt + 1);
                var delay = CalculateDelay(attempt, baseDelayMs);
                await Task.Delay(delay, cancellationToken);
            }
        }
    }

    public static async Task ExecuteWithRetryAsync(
        Func<CancellationToken, Task> action,
        int maxRetries,
        int baseDelayMs,
        CancellationToken cancellationToken,
        Action<Exception, int>? onRetry = null)
    {
        await ExecuteWithRetryAsync(async ct =>
        {
            await action(ct);
            return true;
        }, maxRetries, baseDelayMs, cancellationToken, onRetry);
    }

    private static TimeSpan CalculateDelay(int attempt, int baseDelayMs)
    {
        // Exponential backoff: base * 2^attempt, capped at 30s, with jitter
        var exponentialMs = baseDelayMs * (1 << attempt);
        var cappedMs = Math.Min(exponentialMs, 30_000);
        var jitter = Random.Shared.Next(0, cappedMs / 4);
        return TimeSpan.FromMilliseconds(cappedMs + jitter);
    }
}
