#if (UseEventProcessing)
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WorkerService.Application.Interfaces;
using WorkerService.Infrastructure.EventBus;
using WorkerService.Domain.Events;
using WorkerService.Workers;
using Xunit;

namespace WorkerService.Tests.UnitTests;

public class EventProcessorWorkerTests
{
    private static readonly IOptions<WorkerSettings> DefaultSettings =
        Options.Create(new WorkerSettings { MaxRetries = 0, RetryBaseDelayMs = 100 });

    [Fact]
    public async Task ExecuteAsync_ShouldDispatchEventToHandler()
    {
        // Arrange
        var bus = new InMemoryEventBus(capacity: 10);
        var handler = new TrackingEventHandler();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IEventHandler<OrderPlacedEvent>>(handler);
        var sp = services.BuildServiceProvider();

        await bus.PublishAsync(new OrderPlacedEvent
        {
            OrderId = 42,
            CustomerName = "Test Customer",
            TotalAmount = 99.99m
        });

        var worker = new EventProcessorWorker(
            NullLogger<EventProcessorWorker>.Instance,
            bus,
            sp.GetRequiredService<IServiceScopeFactory>(),
            DefaultSettings);

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

        // Act
        await worker.StartAsync(cts.Token);
        await Task.Delay(500);
        cts.Cancel();
        await worker.StopAsync(CancellationToken.None);

        // Assert
        Assert.True(handler.WasCalled);
        Assert.NotNull(handler.ReceivedEvent);
        Assert.Equal(42, handler.ReceivedEvent!.OrderId);
        Assert.Equal("Test Customer", handler.ReceivedEvent.CustomerName);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldContinueOnMissingHandler()
    {
        // Arrange — no handler registered
        var bus = new InMemoryEventBus(capacity: 10);

        var services = new ServiceCollection();
        services.AddLogging();
        var sp = services.BuildServiceProvider();

        await bus.PublishAsync(new OrderPlacedEvent
        {
            OrderId = 1,
            CustomerName = "No Handler",
            TotalAmount = 10m
        });

        var worker = new EventProcessorWorker(
            NullLogger<EventProcessorWorker>.Instance,
            bus,
            sp.GetRequiredService<IServiceScopeFactory>(),
            DefaultSettings);

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

        // Act — should not throw even without a registered handler
        await worker.StartAsync(cts.Token);
        await Task.Delay(500);
        cts.Cancel();
        await worker.StopAsync(CancellationToken.None);

        // Assert — event was consumed (no longer pending)
        Assert.Equal(0, bus.PendingCount);
    }

    private class TrackingEventHandler : IEventHandler<OrderPlacedEvent>
    {
        public bool WasCalled { get; private set; }
        public OrderPlacedEvent? ReceivedEvent { get; private set; }

        public Task HandleAsync(OrderPlacedEvent @event, CancellationToken cancellationToken)
        {
            WasCalled = true;
            ReceivedEvent = @event;
            return Task.CompletedTask;
        }
    }
}
#endif
