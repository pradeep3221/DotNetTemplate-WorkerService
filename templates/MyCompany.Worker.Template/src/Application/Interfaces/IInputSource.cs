namespace WorkerService.Application.Interfaces;

public interface IInputSource<T>
{
    Task<IEnumerable<T>> ReadBatchAsync(int batchSize, CancellationToken cancellationToken);
}
