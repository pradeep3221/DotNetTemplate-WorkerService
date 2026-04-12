using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WorkerService.Shared.Helpers;
using WorkerService.Workers;

namespace WorkerService.Application.Services;

public class JobService : IJobService, IDisposable
{
    private readonly IInputSource<MyEntity> _inputSource;
    private readonly IOutputSink<MyEntity> _outputSink;
    private readonly ILogger<JobService> _logger;
    private readonly SemaphoreSlim _semaphore;
    private readonly int _batchSize;
    private readonly int _maxRetries;
    private readonly int _retryBaseDelayMs;

    public JobService(IInputSource<MyEntity> inputSource, IOutputSink<MyEntity> outputSink, ILogger<JobService> logger, IOptions<WorkerSettings> settings)
    {
        _inputSource = inputSource;
        _outputSink = outputSink;
        _logger = logger;
        _semaphore = new SemaphoreSlim(settings.Value.MaxConcurrency);
        _batchSize = settings.Value.BatchSize;
        _maxRetries = settings.Value.MaxRetries;
        _retryBaseDelayMs = settings.Value.RetryBaseDelayMs;
    }

    public async Task RunJobsAsync(CancellationToken cancellationToken)
    {
        var items = await _inputSource.ReadBatchAsync(_batchSize, cancellationToken);
        var batch = items.ToList();

        if (batch.Count == 0)
        {
            _logger.LogDebug("No pending items to process.");
            return;
        }

        _logger.LogInformation("Processing batch of {Count} items.", batch.Count);

        var tasks = batch.Select(item => ProcessWithThrottleAsync(item, cancellationToken));
        await Task.WhenAll(tasks);
    }

    private async Task ProcessWithThrottleAsync(MyEntity item, CancellationToken token)
    {
        await _semaphore.WaitAsync(token);
        try
        {
            await RetryHelper.ExecuteWithRetryAsync(
                ct => ProcessItemAsync(item, ct),
                _maxRetries,
                _retryBaseDelayMs,
                token,
                onRetry: (ex, attempt) =>
                    _logger.LogWarning(ex, "Retry {Attempt}/{MaxRetries} for item {ItemId}.", attempt, _maxRetries, item.Id));
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task ProcessItemAsync(MyEntity item, CancellationToken token)
    {
        _logger.LogInformation("Processing item {ItemId}", item.Id);
        await Task.Delay(500, token); // Simulate async I/O
        await _outputSink.WriteAsync(item, token);
    }

    public void Dispose()
    {
        _semaphore.Dispose();
        GC.SuppressFinalize(this);
    }
}
