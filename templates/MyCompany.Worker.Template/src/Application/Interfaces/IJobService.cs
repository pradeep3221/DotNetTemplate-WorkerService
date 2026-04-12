namespace WorkerService.Application.Interfaces;

public interface IJobService
{
    Task RunJobsAsync(CancellationToken cancellationToken);
}
