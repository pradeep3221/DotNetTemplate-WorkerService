#if (UseQueueConsumer)
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkerService.Application.Interfaces;

namespace WorkerService.Workers;

public class QueueConsumerWorker : BackgroundService
{
    private readonly ILogger<QueueConsumerWorker> _logger;
    private readonly IBackgroundTaskQueue _taskQueue;
    private readonly IServiceScopeFactory _scopeFactory;

    public QueueConsumerWorker(
        ILogger<QueueConsumerWorker> logger,
        IBackgroundTaskQueue taskQueue,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _taskQueue = taskQueue;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("QueueConsumerWorker started. Waiting for work items...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var workItem = await _taskQueue.DequeueAsync(stoppingToken);

                using var scope = _scopeFactory.CreateScope();
                await workItem(scope.ServiceProvider, stoppingToken);

                _logger.LogInformation("Work item completed. Queue depth: {Depth}", _taskQueue.Count);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing queued work item.");
            }
        }

        _logger.LogInformation("QueueConsumerWorker stopped.");
    }
}
#endif
