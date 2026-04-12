namespace WorkerService.Application.Interfaces;

public interface IOutputSink<T>
{
    Task WriteAsync(T item, CancellationToken cancellationToken);
}
