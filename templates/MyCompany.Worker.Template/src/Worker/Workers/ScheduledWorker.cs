#if (UseScheduledJobs)
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WorkerService.Application.Interfaces;

namespace WorkerService.Workers;

public class ScheduledWorker : BackgroundService
{
    private readonly ILogger<ScheduledWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly WorkerSettings _settings;

    public ScheduledWorker(
        ILogger<ScheduledWorker> logger,
        IServiceScopeFactory scopeFactory,
        IOptions<WorkerSettings> settings)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ScheduledWorker started at: {Time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var jobService = scope.ServiceProvider.GetRequiredService<IJobService>();
                await jobService.RunJobsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in scheduled job execution.");
            }

            await Task.Delay(TimeSpan.FromSeconds(_settings.IntervalSeconds), stoppingToken);
        }

        _logger.LogInformation("ScheduledWorker stopped at: {Time}", DateTimeOffset.Now);
    }
}
#endif
