using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Repositories;

/// <summary>
/// In-memory repository for demo/template purposes.
/// Replace with a real data store (EF Core, Dapper, etc.) in production.
/// </summary>
public class InMemoryRepository : IRepository
{
    private readonly List<MyEntity> _entities = new()
    {
        new MyEntity { Id = 1, IsProcessed = false, Name = "Job1" },
        new MyEntity { Id = 2, IsProcessed = false, Name = "Job2" }
    };

    public Task<IEnumerable<MyEntity>> GetPendingItemsAsync(int batchSize, CancellationToken cancellationToken)
    {
        var pending = _entities.Where(e => !e.IsProcessed).Take(batchSize);
        return Task.FromResult(pending.AsEnumerable());
    }

    public Task MarkAsProcessedAsync(int id, CancellationToken cancellationToken)
    {
        var entity = _entities.FirstOrDefault(e => e.Id == id);
        if (entity != null)
        {
            entity.IsProcessed = true;
        }
        return Task.CompletedTask;
    }
}
