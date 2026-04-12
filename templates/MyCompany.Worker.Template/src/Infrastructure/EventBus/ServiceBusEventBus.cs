#if (UseServiceBusEvents)
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Events;

namespace WorkerService.Infrastructure.EventBus;

/// <summary>
/// Event bus backed by Azure Service Bus topics and subscriptions.
/// Configure via "AzureServiceBus" section in appsettings.json.
/// </summary>
public class ServiceBusEventBus : IEventBus, IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;
    private readonly ServiceBusReceiver _receiver;

    public ServiceBusEventBus(string connectionString, string topicName, string subscriptionName)
    {
        _client = new ServiceBusClient(connectionString);
        _sender = _client.CreateSender(topicName);
        _receiver = _client.CreateReceiver(topicName, subscriptionName);
    }

    public async ValueTask PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        var payload = JsonSerializer.Serialize(@event, @event.GetType());
        var envelope = JsonSerializer.Serialize(new { Type = @event.GetType().FullName, Payload = payload });
        var message = new ServiceBusMessage(envelope)
        {
            ContentType = "application/json",
            Subject = @event.EventType,
            MessageId = @event.Id.ToString()
        };
        await _sender.SendMessageAsync(message, cancellationToken);
    }

    public async ValueTask<IntegrationEvent> ConsumeAsync(CancellationToken cancellationToken)
    {
        var message = await _receiver.ReceiveMessageAsync(cancellationToken: cancellationToken);
        if (message is null)
        {
            await Task.Delay(500, cancellationToken);
            return await ConsumeAsync(cancellationToken);
        }

        var json = message.Body.ToString();
        var doc = JsonDocument.Parse(json);
        var typeName = doc.RootElement.GetProperty("Type").GetString()!;
        var payload = doc.RootElement.GetProperty("Payload").GetString()!;

        var type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.FullName == typeName);

        if (type is not null && JsonSerializer.Deserialize(payload, type) is IntegrationEvent @event)
        {
            await _receiver.CompleteMessageAsync(message, cancellationToken);
            return @event;
        }

        await _receiver.DeadLetterMessageAsync(message, "UnknownType", $"Could not resolve type: {typeName}", cancellationToken);
        throw new InvalidOperationException($"Unknown event type: {typeName}");
    }

    public int PendingCount => 0;

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
        await _receiver.DisposeAsync();
        await _client.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
#endif
