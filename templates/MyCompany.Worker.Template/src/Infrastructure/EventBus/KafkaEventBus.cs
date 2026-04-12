#if (UseKafkaEvents)
using System.Text.Json;
using Confluent.Kafka;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Events;

namespace WorkerService.Infrastructure.EventBus;

/// <summary>
/// Event bus backed by Apache Kafka.
/// Configure via "Kafka" section in appsettings.json.
/// </summary>
public class KafkaEventBus : IEventBus, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly IConsumer<string, string> _consumer;
    private readonly string _topic;

    public KafkaEventBus(string bootstrapServers, string topic, string groupId)
    {
        _topic = topic;

        var producerConfig = new ProducerConfig { BootstrapServers = bootstrapServers };
        _producer = new ProducerBuilder<string, string>(producerConfig).Build();

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };
        _consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        _consumer.Subscribe(_topic);
    }

    public async ValueTask PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        var payload = JsonSerializer.Serialize(@event, @event.GetType());
        var envelope = JsonSerializer.Serialize(new { Type = @event.GetType().FullName, Payload = payload });

        await _producer.ProduceAsync(_topic, new Message<string, string>
        {
            Key = @event.EventType,
            Value = envelope
        }, cancellationToken);
    }

    public ValueTask<IntegrationEvent> ConsumeAsync(CancellationToken cancellationToken)
    {
        var result = _consumer.Consume(cancellationToken);

        var doc = JsonDocument.Parse(result.Message.Value);
        var typeName = doc.RootElement.GetProperty("Type").GetString()!;
        var payload = doc.RootElement.GetProperty("Payload").GetString()!;

        var type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.FullName == typeName);

        if (type is not null && JsonSerializer.Deserialize(payload, type) is IntegrationEvent @event)
        {
            return ValueTask.FromResult(@event);
        }

        throw new InvalidOperationException($"Unknown event type: {typeName}");
    }

    public int PendingCount => 0;

    public void Dispose()
    {
        _producer.Dispose();
        _consumer.Close();
        _consumer.Dispose();
        GC.SuppressFinalize(this);
    }
}
#endif
