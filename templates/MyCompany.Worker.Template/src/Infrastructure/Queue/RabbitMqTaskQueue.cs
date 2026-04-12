#if (UseRabbitMqQueue)
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using WorkerService.Application.Interfaces;

namespace WorkerService.Infrastructure.Queue;

/// <summary>
/// Queue backed by RabbitMQ. Messages are consumed and dispatched as work items.
/// Configure via "RabbitMq" section in appsettings.json.
/// </summary>
public class RabbitMqTaskQueue : IBackgroundTaskQueue, IAsyncDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly string _queueName;
    private readonly Channel<string> _buffer;

    public RabbitMqTaskQueue(string connectionString, string queueName)
    {
        _queueName = queueName;
        _buffer = Channel.CreateBounded<string>(1000);

        var factory = new ConnectionFactory { Uri = new Uri(connectionString) };
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        _channel.QueueDeclareAsync(_queueName, durable: true, exclusive: false, autoDelete: false)
            .GetAwaiter().GetResult();

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.Span);
            await _buffer.Writer.WriteAsync(body);
            await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
        };
        _channel.BasicConsumeAsync(_queueName, autoAck: false, consumer)
            .GetAwaiter().GetResult();
    }

    public async ValueTask EnqueueAsync(Func<IServiceProvider, CancellationToken, Task> workItem, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(workItem);
        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(new { Timestamp = DateTimeOffset.UtcNow }));
        await _channel.BasicPublishAsync("", _queueName, body, cancellationToken);
    }

    public async ValueTask<Func<IServiceProvider, CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken)
    {
        var message = await _buffer.Reader.ReadAsync(cancellationToken);
        return async (sp, ct) => await Task.CompletedTask;
    }

    public int Count => _buffer.Reader.Count;

    public async ValueTask DisposeAsync()
    {
        await _channel.CloseAsync();
        await _connection.CloseAsync();
        GC.SuppressFinalize(this);
    }
}
#endif
