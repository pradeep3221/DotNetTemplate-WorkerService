#if (UseEventProcessing)
using Microsoft.Extensions.Logging.Abstractions;
using WorkerService.Domain.Events;
using WorkerService.Infrastructure.EventHandlers;
using Xunit;

namespace WorkerService.Tests.UnitTests;

public class OrderPlacedEventHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldCompleteSuccessfully()
    {
        var handler = new OrderPlacedEventHandler(
            NullLogger<OrderPlacedEventHandler>.Instance);

        var @event = new OrderPlacedEvent
        {
            OrderId = 42,
            CustomerName = "Test Customer",
            TotalAmount = 99.99m
        };

        // Should complete without throwing
        await handler.HandleAsync(@event, CancellationToken.None);
    }

    [Fact]
    public void ParameterizedConstructor_ShouldSetProperties()
    {
        var @event = new OrderPlacedEvent(1, "Customer", 50.00m);

        Assert.Equal(1, @event.OrderId);
        Assert.Equal("Customer", @event.CustomerName);
        Assert.Equal(50.00m, @event.TotalAmount);
    }

    [Fact]
    public void ParameterizedConstructor_ShouldRejectInvalidOrderId()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OrderPlacedEvent(0, "Customer", 50.00m));
    }

    [Fact]
    public void ParameterizedConstructor_ShouldRejectNullCustomerName()
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new OrderPlacedEvent(1, null!, 50.00m));
    }

    [Fact]
    public void ParameterizedConstructor_ShouldRejectEmptyCustomerName()
    {
        Assert.Throws<ArgumentException>(() =>
            new OrderPlacedEvent(1, "", 50.00m));
    }

    [Fact]
    public void ParameterizedConstructor_ShouldRejectZeroAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OrderPlacedEvent(1, "Customer", 0m));
    }

    [Fact]
    public void ParameterizedConstructor_ShouldRejectNegativeAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OrderPlacedEvent(1, "Customer", -10m));
    }
}
#endif
