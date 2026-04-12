namespace WorkerService.Workers;

public class WorkerSettings
{
    public int IntervalSeconds { get; set; } = 60;
    public int MaxConcurrency { get; set; } = 3;
    public int BatchSize { get; set; } = 50;
    public int MaxRetries { get; set; } = 3;
    public int RetryBaseDelayMs { get; set; } = 500;
#if (UseQueueConsumer)
    public int QueueCapacity { get; set; } = 100;
#endif
#if (UseEventProcessing)
    public int EventBusCapacity { get; set; } = 1000;
#endif
}
