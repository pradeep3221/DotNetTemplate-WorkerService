#if (UseServiceBusQueue)
using Azure.Messaging.ServiceBus;
using WorkerService.Application.Interfaces;

namespace WorkerService.Infrastructure.Queue;

/// <summary>
/// Queue backed by Azure Service Bus.
/// Configure via "AzureServiceBus" section in appsettings.json.
/// </summary>
public class ServiceBusTaskQueue : IBackgroundTaskQueue, IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;
    private readonly ServiceBusReceiver _receiver;

    public ServiceBusTaskQueue(string connectionString, string queueName)
    {
        _client = new ServiceBusClient(connectionString);
        _sender = _client.CreateSender(queueName);
        _receiver = _client.CreateReceiver(queueName);
    }

    public async ValueTask EnqueueAsync(Func<IServiceProvider, CancellationToken, Task> workItem, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(workItem);
        var message = new ServiceBusMessage($"{{\"Timestamp\":\"{DateTimeOffset.UtcNow:O}\"}}")
        {
            ContentType = "application/json"
        };
        await _sender.SendMessageAsync(message, cancellationToken);
    }

    public async ValueTask<Func<IServiceProvider, CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken)
    {
        var message = await _receiver.ReceiveMessageAsync(cancellationToken: cancellationToken);
        if (message is null)
        {
            await Task.Delay(500, cancellationToken);
            return await DequeueAsync(cancellationToken);
        }

        return async (sp, ct) =>
        {
            try
            {
                var body = message.Body.ToString();
                await Task.CompletedTask;
                await _receiver.CompleteMessageAsync(message, ct);
            }
            catch
            {
                await _receiver.AbandonMessageAsync(message, cancellationToken: ct);
                throw;
            }
        };
    }

    public int Count => 0;

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
        await _receiver.DisposeAsync();
        await _client.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
#endif
