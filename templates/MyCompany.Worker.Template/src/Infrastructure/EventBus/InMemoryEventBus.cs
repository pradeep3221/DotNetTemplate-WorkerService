#if (UseInMemoryEvents)
using System.Threading.Channels;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Events;

namespace WorkerService.Infrastructure.EventBus;

public class InMemoryEventBus : IEventBus
{
    private readonly Channel<IntegrationEvent> _channel;

    public InMemoryEventBus(int capacity = 1000)
    {
        _channel = Channel.CreateBounded<IntegrationEvent>(new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = false,
            SingleWriter = false
        });
    }

    public async ValueTask PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        await _channel.Writer.WriteAsync(@event, cancellationToken);
    }

    public async ValueTask<IntegrationEvent> ConsumeAsync(CancellationToken cancellationToken)
    {
        return await _channel.Reader.ReadAsync(cancellationToken);
    }

    public int PendingCount => _channel.Reader.Count;
}
#endif
