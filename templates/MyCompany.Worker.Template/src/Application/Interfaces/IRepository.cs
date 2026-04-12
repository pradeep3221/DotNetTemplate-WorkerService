using WorkerService.Domain.Models;

namespace WorkerService.Application.Interfaces;

public interface IRepository
{
    Task<IEnumerable<MyEntity>> GetPendingItemsAsync(int batchSize, CancellationToken cancellationToken);
    Task MarkAsProcessedAsync(int id, CancellationToken cancellationToken);
}
