#if (UseEventProcessing)
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Events;
using WorkerService.Shared.Helpers;

namespace WorkerService.Workers;

public class EventProcessorWorker : BackgroundService
{
    private readonly ILogger<EventProcessorWorker> _logger;
    private readonly IEventBus _eventBus;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly WorkerSettings _settings;

    public EventProcessorWorker(
        ILogger<EventProcessorWorker> logger,
        IEventBus eventBus,
        IServiceScopeFactory scopeFactory,
        IOptions<WorkerSettings> settings)
    {
        _logger = logger;
        _eventBus = eventBus;
        _scopeFactory = scopeFactory;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EventProcessorWorker started. Listening for events...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var @event = await _eventBus.ConsumeAsync(stoppingToken);
                _logger.LogInformation("Received event: {EventType} ({EventId})", @event.EventType, @event.Id);

                using var scope = _scopeFactory.CreateScope();
                await RetryHelper.ExecuteWithRetryAsync(
                    ct => DispatchEventAsync(scope.ServiceProvider, @event, ct),
                    _settings.MaxRetries,
                    _settings.RetryBaseDelayMs,
                    stoppingToken,
                    onRetry: (ex, attempt) =>
                        _logger.LogWarning(ex, "Retry {Attempt}/{MaxRetries} for event {EventId}.", attempt, _settings.MaxRetries, @event.Id));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing event.");
            }
        }

        _logger.LogInformation("EventProcessorWorker stopped.");
    }

    private static async Task DispatchEventAsync(IServiceProvider serviceProvider, IntegrationEvent @event, CancellationToken ct)
    {
        var handlerType = typeof(IEventHandler<>).MakeGenericType(@event.GetType());
        var handler = serviceProvider.GetService(handlerType);

        if (handler is null) return;

        var method = handlerType.GetMethod(nameof(IEventHandler<IntegrationEvent>.HandleAsync));
        if (method is null)
            throw new InvalidOperationException($"HandleAsync method not found on {handlerType.Name}");

        if (method.Invoke(handler, new object[] { @event, ct }) is Task task)
            await task;
    }
}
#endif
