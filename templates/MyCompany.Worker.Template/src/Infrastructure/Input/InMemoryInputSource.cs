#if (UseInMemoryInput)
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Input;

/// <summary>
/// In-memory input source with seeded data for demo/prototype purposes.
/// Replace with a real data source (Database, File, API) in production.
/// </summary>
public class InMemoryInputSource : IInputSource<MyEntity>
{
    private readonly List<MyEntity> _entities = new()
    {
        new MyEntity { Id = 1, IsProcessed = false, Name = "Job1" },
        new MyEntity { Id = 2, IsProcessed = false, Name = "Job2" }
    };

    public Task<IEnumerable<MyEntity>> ReadBatchAsync(int batchSize, CancellationToken cancellationToken)
    {
        var pending = _entities.Where(e => !e.IsProcessed).Take(batchSize);
        return Task.FromResult(pending.AsEnumerable());
    }
}
#endif
