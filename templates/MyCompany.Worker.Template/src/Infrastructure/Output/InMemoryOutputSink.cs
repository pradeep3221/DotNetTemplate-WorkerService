#if (UseInMemoryOutput)
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Output;

/// <summary>
/// In-memory output sink for demo/prototype purposes.
/// Marks entities as processed on the original object reference.
/// Replace with a real data sink (Database, File, API) in production.
/// </summary>
public class InMemoryOutputSink : IOutputSink<MyEntity>
{
    public Task WriteAsync(MyEntity item, CancellationToken cancellationToken)
    {
        item.IsProcessed = true;
        return Task.CompletedTask;
    }
}
#endif
