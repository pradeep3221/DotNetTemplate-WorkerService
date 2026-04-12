# Worker Service — Clean Architecture

A .NET 9 Worker Service following Clean Architecture with four configurable worker patterns.

## Worker Patterns

| Pattern            | Class                  | Description                                      |
|--------------------|------------------------|--------------------------------------------------|
| **Scheduled Jobs** | `ScheduledWorker`      | Periodic batch processing on a configurable timer |
| **Queue Consumer** | `QueueConsumerWorker`  | Bounded `Channel<T>` producer/consumer            |
| **Event Processor**| `EventProcessorWorker` | In-memory event bus with `IEventBus`              |
| **ETL Pipeline**   | `PipelineWorker`       | TPL Dataflow pipeline via `IPipelineBuilder<T>`   |

## Getting Started

1. **Configure settings** — edit `src/Shared/Configuration/appsettings.json`:
   ```json
   {
     "WorkerSettings": {
       "IntervalSeconds": 60,
       "MaxConcurrency": 3,
       "BatchSize": 50,
       "MaxRetries": 3,
       "RetryBaseDelayMs": 500
     }
   }
   ```
2. **Run the worker:**
   ```powershell
   cd src/Worker
   dotnet run
   ```
3. **Run tests:**
   ```powershell
   dotnet test
   ```

## Project Structure

```
src/
├── Application/           # IJobService, IEventBus, IPipelineBuilder
├── Domain/                # MyEntity, IntegrationEvent, PipelineContext
├── Infrastructure/        # InMemoryRepository, BackgroundTaskQueue, EventHandlers, Logging
├── Shared/                # appsettings.json, Constants, Extensions, RetryHelper
└── Worker/                # Program.cs, Workers/, WorkerSettings
tests/
├── Fixtures/              # TestDataBuilder
├── IntegrationTests/      # RepositoryIntegrationTests
└── UnitTests/             # JobService, Queue, EventBus, Pipeline tests
```

## Configuration

All settings in `appsettings.json` bind to `IOptions<WorkerSettings>`:

| Setting            | Default | Description                            |
|--------------------|---------|----------------------------------------|
| `IntervalSeconds`  | `60`    | Delay between scheduled job executions |
| `MaxConcurrency`   | `3`     | Maximum parallel tasks per batch       |
| `BatchSize`        | `50`    | Maximum items fetched per batch cycle  |
| `MaxRetries`       | `3`     | Retry attempts for transient failures  |
| `RetryBaseDelayMs` | `500`   | Base delay (ms) for exponential backoff|
| `QueueCapacity`    | `100`   | Bounded channel capacity (Queue)       |
| `EventBusCapacity` | `1000`  | Event bus channel capacity             |

## Async Best Practices

- Use `async Task` for all service/repository methods — never block with `.Result` or `.Wait()`
- Pass `CancellationToken` through every async call for graceful shutdown
- Use `Task.Delay` instead of `Thread.Sleep` for intervals
- Use `Task.WhenAll` or `SemaphoreSlim` for throttled parallelism

| Anti-Pattern                            | Recommended              |
|-----------------------------------------|--------------------------|
| `.Result` or `.Wait()` on tasks         | Always use `await`       |
| `async void` methods                    | Use `async Task`         |
| `Task.Run()` inside `BackgroundService` | Use built-in async loop  |
| `Thread.Sleep()`                        | `await Task.Delay()`     |
| Ignoring `CancellationToken`            | Pass it through all calls|

## Future Enhancements

### Health Checks
- `Microsoft.Extensions.Diagnostics.HealthChecks` for liveness/readiness probes
- TCP health endpoint for Kubernetes/container orchestration
- Custom health checks per worker (queue depth, pipeline throughput)

### OpenTelemetry & Observability
- Distributed tracing via `OpenTelemetry.Extensions.Hosting`
- `ActivitySource` instrumentation in each worker
- Metrics export (job duration, queue depth, pipeline latency) to Prometheus/OTLP

### External Message Brokers
- RabbitMQ via `RabbitMQ.Client`
- Azure Service Bus via `Azure.Messaging.ServiceBus`
- Apache Kafka via `Confluent.Kafka`
- Dead Letter Queue routing for failed messages

### Resilience (Polly)
- `Microsoft.Extensions.Http.Resilience` for retry/circuit-breaker pipelines
- Configurable exponential backoff with jitter per worker type
- Circuit breaker for external dependency calls

### Advanced Scheduling (Hangfire / Quartz.NET)
- Hangfire for persistent job queues with dashboard UI
- Quartz.NET for cron-based scheduling with job store persistence
- Distributed locking across multiple worker instances

### Additional Patterns
- `IHostedLifecycleService` for startup/shutdown hooks
- Outbox pattern for reliable event publishing
- Rate limiting with `System.Threading.RateLimiting`
- Redis-backed persistent queues and distributed locks

## Advanced Feature Samples & Technical Details

### Health Checks
**Sample Registration:**
```csharp
services.AddHealthChecks()
    .AddSqlServer(connectionString)
    .AddRabbitMQ(rabbitMqConnectionString);
```
**Configuration:**
```json
{
  "HealthChecks": {
    "Enabled": true,
    "Endpoints": ["/health"]
  }
}
```
**Explanation:**
Health checks allow external systems (e.g., Kubernetes) to monitor service health and trigger restarts if dependencies fail.

---
### Metrics
**Sample Registration:**
```csharp
services.AddOpenTelemetryMetrics(builder =>
{
    builder.AddAspNetCoreInstrumentation();
    builder.AddPrometheusExporter();
});
```
**Configuration:**
```json
{
  "Metrics": {
    "Provider": "Prometheus",
    "Enabled": true
  }
}
```
**Explanation:**
Metrics provide visibility into job throughput, error rates, and performance. Prometheus/OpenTelemetry can scrape and visualize these metrics.

---
### Distributed Locking
**Sample Usage:**
```csharp
await _distributedLock.AcquireAsync("job-lock", cancellationToken);
try {
    // Process job
} finally {
    await _distributedLock.ReleaseAsync("job-lock");
}
```
**Configuration:**
```json
{
  "DistributedLocking": {
    "Provider": "Redis",
    "ConnectionString": "localhost:6379"
  }
}
```
**Explanation:**
Distributed locks prevent multiple workers from processing the same job concurrently, ensuring data consistency in distributed environments.

---
### Retry Policies
**Built-in `RetryHelper`:**
The template includes a built-in `RetryHelper` with exponential backoff and jitter (configurable via `MaxRetries` and `RetryBaseDelayMs`). For advanced scenarios, consider Polly:
```csharp
var policy = Policy
    .Handle<Exception>()
    .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(attempt));
await policy.ExecuteAsync(() => _queueService.ReceiveMessagesAsync());
```
**Configuration:**
```json
{
  "RetryPolicy": {
    "Type": "Polly",
    "MaxRetries": 3,
    "BackoffSeconds": 2
  }
}
```
**Explanation:**
Retry policies automatically handle transient failures, improving reliability for queue and database operations.

---
### Dead Letter Queue (DLQ)
**Sample Usage:**
```csharp
if (processingFailed)
    await _dlqService.SendAsync(failedMessage);
```
**Configuration:**
```json
{
  "DeadLetterQueue": {
    "Enabled": true,
    "QueueName": "dlq-jobs"
  }
}
```
**Explanation:**
DLQ stores failed messages for later inspection and recovery, preventing data loss and enabling troubleshooting.

---
### Custom Startup Tasks
**Sample Registration:**
```csharp
services.AddHostedService<MigrationStartupTask>();
```
**Configuration:**
```json
{
  "StartupTasks": {
    "RunMigrations": true,
    "WarmUpCache": true
  }
}
```
**Explanation:**
Custom startup tasks allow you to run migrations, warm-up routines, or other initialization logic before the worker starts processing jobs.

---

## License
MIT

