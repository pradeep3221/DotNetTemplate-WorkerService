using Xunit;
using WorkerService.Infrastructure.EventBus;
using WorkerService.Domain.Events;

namespace WorkerService.Tests.UnitTests;

public class InMemoryEventBusTests
{
    [Fact]
    public async Task PublishAndConsume_ShouldReturnSameEvent()
    {
        var bus = new InMemoryEventBus(capacity: 10);
        var expected = new OrderPlacedEvent
        {
            OrderId = 42,
            CustomerName = "Test Customer",
            TotalAmount = 99.99m
        };

        await bus.PublishAsync(expected);
        var consumed = await bus.ConsumeAsync(CancellationToken.None);

        Assert.IsType<OrderPlacedEvent>(consumed);
        var actual = (OrderPlacedEvent)consumed;
        Assert.Equal(expected.OrderId, actual.OrderId);
        Assert.Equal(expected.CustomerName, actual.CustomerName);
        Assert.Equal(expected.TotalAmount, actual.TotalAmount);
    }

    [Fact]
    public async Task PendingCount_ShouldReflectPublishedEvents()
    {
        var bus = new InMemoryEventBus(capacity: 10);

        await bus.PublishAsync(new OrderPlacedEvent { OrderId = 1 });
        await bus.PublishAsync(new OrderPlacedEvent { OrderId = 2 });

        Assert.Equal(2, bus.PendingCount);

        await bus.ConsumeAsync(CancellationToken.None);
        Assert.Equal(1, bus.PendingCount);
    }
}
