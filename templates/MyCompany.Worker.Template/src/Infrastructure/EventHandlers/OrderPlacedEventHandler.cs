#if (UseEventProcessing)
using Microsoft.Extensions.Logging;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Events;

namespace WorkerService.Infrastructure.EventHandlers;

public class OrderPlacedEventHandler : IEventHandler<OrderPlacedEvent>
{
    private readonly ILogger<OrderPlacedEventHandler> _logger;

    public OrderPlacedEventHandler(ILogger<OrderPlacedEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(OrderPlacedEvent @event, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing OrderPlacedEvent: OrderId={OrderId}, Customer={Customer}, Amount={Amount:C}",
            @event.OrderId, @event.CustomerName, @event.TotalAmount);

        // TODO: Replace with real business logic (send email, update inventory, etc.)
        await Task.Delay(200, cancellationToken);

        _logger.LogInformation("OrderPlacedEvent {EventId} processed successfully.", @event.Id);
    }
}
#endif
