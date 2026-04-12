#if (UseEventProcessing)
using WorkerService.Domain.Events;

namespace WorkerService.Application.Interfaces;

public interface IEventBus
{
    ValueTask PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) where TEvent : IntegrationEvent;
    ValueTask<IntegrationEvent> ConsumeAsync(CancellationToken cancellationToken);
    int PendingCount { get; }
}
#endif
