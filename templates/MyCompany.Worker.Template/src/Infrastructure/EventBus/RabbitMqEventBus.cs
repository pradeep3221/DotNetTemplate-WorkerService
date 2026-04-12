#if (UseRabbitMqEvents)
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Events;

namespace WorkerService.Infrastructure.EventBus;

/// <summary>
/// Event bus backed by RabbitMQ fanout exchange.
/// Events are serialized with a type envelope for polymorphic deserialization.
/// Configure via "RabbitMq" section in appsettings.json.
/// </summary>
public class RabbitMqEventBus : IEventBus, IAsyncDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly string _exchangeName;
    private readonly Channel<IntegrationEvent> _buffer;

    public RabbitMqEventBus(string connectionString, string exchangeName)
    {
        _exchangeName = exchangeName;
        _buffer = Channel.CreateBounded<IntegrationEvent>(1000);

        var factory = new ConnectionFactory { Uri = new Uri(connectionString) };
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

        _channel.ExchangeDeclareAsync(_exchangeName, ExchangeType.Fanout, durable: true)
            .GetAwaiter().GetResult();
        var queueName = $"{_exchangeName}.{Environment.MachineName}.{Guid.NewGuid().ToString()[..8]}";
        _channel.QueueDeclareAsync(queueName, durable: false, exclusive: true, autoDelete: true)
            .GetAwaiter().GetResult();
        _channel.QueueBindAsync(queueName, _exchangeName, "")
            .GetAwaiter().GetResult();

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += OnMessageReceivedAsync;
        _channel.BasicConsumeAsync(queueName, autoAck: true, consumer)
            .GetAwaiter().GetResult();
    }

    public async ValueTask PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        var payload = JsonSerializer.Serialize(@event, @event.GetType());
        var envelope = JsonSerializer.Serialize(new { Type = @event.GetType().FullName, Payload = payload });
        var body = Encoding.UTF8.GetBytes(envelope);
        await _channel.BasicPublishAsync(_exchangeName, "", body, cancellationToken);
    }

    public async ValueTask<IntegrationEvent> ConsumeAsync(CancellationToken cancellationToken)
    {
        return await _buffer.Reader.ReadAsync(cancellationToken);
    }

    public int PendingCount => _buffer.Reader.Count;

    private async Task OnMessageReceivedAsync(object sender, BasicDeliverEventArgs e)
    {
        var json = Encoding.UTF8.GetString(e.Body.Span);
        var doc = JsonDocument.Parse(json);
        var typeName = doc.RootElement.GetProperty("Type").GetString()!;
        var payload = doc.RootElement.GetProperty("Payload").GetString()!;

        var type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.FullName == typeName);

        if (type is not null && JsonSerializer.Deserialize(payload, type) is IntegrationEvent @event)
        {
            await _buffer.Writer.WriteAsync(@event);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _channel.CloseAsync();
        await _connection.CloseAsync();
        GC.SuppressFinalize(this);
    }
}
#endif
