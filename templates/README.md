# 🚀 .NET 9 Worker Service Template - Clean Architecture & Configurable Patterns

A production-ready, enterprise-grade .NET 9 Worker Service template with **four configurable worker patterns** and **Clean Architecture**. Choose your worker type, logging framework, and testing framework at project creation time.

## ✨ Key Features

### 🏗️ **Four Worker Patterns**
- **Scheduled Jobs** — Periodic batch processing with configurable timer loops
- **Queue Consumer** — Bounded `Channel<T>` producer/consumer for fire-and-forget tasks
- **Event Processor** — In-memory event bus with `IEventBus` for domain event handling
- **ETL Pipeline** — TPL Dataflow pipeline with fluent `IPipelineBuilder<T>` builder

### ⚙️ **Fully Configurable Stack**
- **Worker Type**: All, Scheduled, QueueConsumer, EventProcessor, or EtlPipeline
- **Logging**: Serilog structured logging or built-in .NET logging
- **Testing**: xUnit or NUnit with full fixture support
- **Docker**: Optional Dockerfile inclusion
- **CI/CD**: Optional GitHub Actions workflow

### 🎯 **Production-Ready Features**
- **Clean Architecture** — Application, Domain, Infrastructure, Shared, Worker layers
- **Async-Safe Patterns** — `BackgroundService` with `IServiceScopeFactory` for proper scoped DI
- **Bounded Channels** — Back-pressure-aware `Channel<T>` for queue and event patterns
- **TPL Dataflow** — `TransformBlock` pipelines for extract-transform-load workflows
- **Bounded Concurrency** — Per-item `SemaphoreSlim` throttling + `Parallel.ForEachAsync` in pipeline
- **Batch Processing** — Configurable `BatchSize` for chunked database reads
- **Retry with Exponential Backoff** — Built-in `RetryHelper` with jitter for transient fault handling
- **Strongly-Typed Config** — `IOptions<WorkerSettings>` binding from `appsettings.json`
- **Graceful Shutdown** — `CancellationToken` propagated throughout all async paths
- **Unit & Integration Tests** — 24 pre-wired tests with `TestDataBuilder` fixtures
- **Best Practices** — SOLID principles, modern C# patterns

## 📦 Installation

### Install from NuGet Package

```powershell
dotnet new install MyCompany.Worker.Template
```

### Install from Local Directory

```powershell
# Navigate to template directory
cd templates/MyCompany.Worker.Template

# Install template
dotnet new install .

# Uninstall template
dotnet new uninstall MyCompany.Worker.Template

# To reinstall the same version of the template package, use '--force' option:
dotnet new install . --force
```

### Verify Installation

```powershell
dotnet new list worker-clean
```

## 🎯 Usage

### Create a New Project

```powershell
# Basic usage with defaults (all worker types, Serilog, xUnit)
dotnet new worker-clean -n MyWorker

# Scheduled jobs only with Serilog
dotnet new worker-clean -n MyScheduler \
  --WorkerType Scheduled \
  --Logging Serilog \
  --TestingFramework xUnit

# Queue consumer with default logging
dotnet new worker-clean -n MyQueueWorker \
  --WorkerType QueueConsumer \
  --Logging Default

# Event processor with Docker and CI/CD
dotnet new worker-clean -n MyEventWorker \
  --WorkerType EventProcessor \
  --IncludeDocker true \
  --IncludeGitHubActions true

# ETL pipeline with NUnit tests
dotnet new worker-clean -n MyPipeline \
  --WorkerType EtlPipeline \
  --TestingFramework NUnit
```

### Template Parameters

| Parameter | Description | Options | Default |
|-----------|-------------|---------|---------|
| `-n, --name` | Name of the project | Any valid name | **Required** |
| `--WorkerType` | Worker pattern to include | `All`, `Scheduled`, `QueueConsumer`, `EventProcessor`, `EtlPipeline` | `All` |
| `--Logging` | Logging framework | `Serilog`, `Default` | `Serilog` |
| `--TestingFramework` | Testing framework | `xUnit`, `NUnit` | `xUnit` |
| `--IncludeDocker` | Include Dockerfile | `true`, `false` | `false` |
| `--IncludeGitHubActions` | Include CI/CD workflow | `true`, `false` | `false` |

### View All Options

```powershell
dotnet new worker-clean --help
```

## 🏗️ Project Structure

```
MyWorker/
├── MyService.sln                       # Solution file with tests folder
├── src/
│   ├── Application/                    # Business logic & interfaces
│   │   ├── Interfaces/                 # IJobService, IEventBus, IPipelineBuilder
│   │   │   ├── IJobService.cs
│   │   │   ├── IRepository.cs
│   │   │   ├── IBackgroundTaskQueue.cs
│   │   │   ├── IEventBus.cs
│   │   │   ├── IEventHandler.cs
│   │   │   └── Pipeline/
│   │   │       ├── IPipelineBuilder.cs
│   │   │       └── IPipelineStep.cs
│   │   └── Services/                   # Service implementations
│   │       ├── JobService.cs
│   │       ├── InMemoryEventBus.cs
│   │       └── Pipeline/
│   │           └── DataflowPipelineBuilder.cs
│   ├── Domain/                         # Core domain models
│   │   ├── Models/
│   │   │   ├── MyEntity.cs
│   │   │   └── PipelineContext.cs
│   │   └── Events/
│   │       ├── IntegrationEvent.cs
│   │       └── OrderPlacedEvent.cs
│   ├── Infrastructure/                 # Data access, external services
│   │   ├── Logging/
│   │   │   └── SerilogConfiguration.cs
│   │   ├── Repositories/
│   │   │   └── InMemoryRepository.cs
│   │   ├── Queue/
│   │   │   └── BackgroundTaskQueue.cs
│   │   └── EventHandlers/
│   │       └── OrderPlacedEventHandler.cs
│   ├── Shared/                         # Cross-cutting concerns
│   │   ├── Configuration/
│   │   │   └── appsettings.json
│   │   ├── Constants/
│   │   │   └── Constants.cs
│   │   └── Helpers/
│   │       ├── Extensions.cs
│   │       └── RetryHelper.cs
│   └── Worker/                         # Background service host
│       ├── Program.cs
│       ├── WorkerService.csproj
│       ├── WorkerSettings.cs
│       └── Workers/
│           ├── ScheduledWorker.cs
│           ├── QueueConsumerWorker.cs
│           ├── EventProcessorWorker.cs
│           └── PipelineWorker.cs
├── tests/                              # Grouped in solution folder
│   ├── Fixtures/
│   │   └── TestDataBuilder.cs
│   ├── IntegrationTests/
│   │   └── RepositoryIntegrationTests.cs
│   └── UnitTests/
│       ├── JobServiceTests.cs
│       ├── BackgroundTaskQueueTests.cs
│       ├── InMemoryEventBusTests.cs
│       ├── DataflowPipelineBuilderTests.cs
│       ├── ScheduledWorkerTests.cs
│       ├── QueueConsumerWorkerTests.cs
│       ├── EventProcessorWorkerTests.cs
│       ├── OrderPlacedEventHandlerTests.cs
│       └── RetryHelperTests.cs
├── QUICKSTART.md
└── README.md
```

**Note:** The template contains all four worker patterns. Based on your `--WorkerType` choice, only the selected worker files and dependencies are included in your generated project.

## 🚀 Getting Started

### 1. Create Project

```powershell
# Install template
dotnet new install .

# Create project with all worker types
dotnet new worker-clean -n MyWorker --Logging Serilog
cd MyWorker
```

### 2. Configure Settings

Edit `src/Shared/Configuration/appsettings.json`:

```json
{
  "WorkerSettings": {
    "IntervalSeconds": 60,
    "MaxConcurrency": 3,
    "BatchSize": 50,
    "MaxRetries": 3,
    "RetryBaseDelayMs": 500,
    "QueueCapacity": 100,
    "EventBusCapacity": 1000
  }
}
```

### 3. Build and Run

```powershell
cd src/Worker
dotnet run
```

### 4. Verify Logs

```
[INF] ScheduledWorker running at: 04/12/2026 10:00:00
[INF] Processing 3 items in batch...
[INF] QueueConsumerWorker waiting for tasks...
```

## 🧪 Running Tests

```powershell
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true

# Run specific test project
dotnet test tests/UnitTests/WorkerService.UnitTests.csproj
```

## 🐳 Docker Support

### Build and Run with Docker

```powershell
# Build image
docker build -t myworker:latest .

# Run container
docker run myworker:latest
```

### Using Docker Compose

```powershell
docker-compose up -d
```

## 📝 Development

### Adding a New Worker Pattern

1. **Create Domain Model** (`src/Domain/Models/NewEntity.cs`)
2. **Create Interface** (`src/Application/Interfaces/INewService.cs`)
3. **Create Service** (`src/Application/Services/NewService.cs`)
4. **Create Worker** (`src/Worker/Workers/NewWorker.cs`)
5. **Register in DI** (`src/Worker/Program.cs`)
6. **Add Tests** (`tests/UnitTests/` and `tests/IntegrationTests/`)

### Example: Scheduled Worker Loop

```csharp
public class ScheduledWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<WorkerSettings> _settings;

    public ScheduledWorker(IServiceScopeFactory scopeFactory, IOptions<WorkerSettings> settings)
    {
        _scopeFactory = scopeFactory;
        _settings = settings;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var jobService = scope.ServiceProvider.GetRequiredService<IJobService>();
            await jobService.RunJobsAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(_settings.Value.IntervalSeconds), stoppingToken);
        }
    }
}
```

### Example: Queue Consumer with Channel\<T\>

```csharp
public class QueueConsumerWorker : BackgroundService
{
    private readonly IBackgroundTaskQueue _queue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var workItem in _queue.DequeueAsync(stoppingToken))
        {
            await workItem(stoppingToken);
        }
    }
}
```

## 🔧 Configuration

### Worker Settings

All worker behavior is controlled via `IOptions<WorkerSettings>`:

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `IntervalSeconds` | `int` | `60` | Delay between scheduled job executions |
| `MaxConcurrency` | `int` | `3` | Maximum parallel tasks for batch processing |
| `BatchSize` | `int` | `50` | Maximum items fetched per batch cycle |
| `MaxRetries` | `int` | `3` | Retry attempts for transient failures |
| `RetryBaseDelayMs` | `int` | `500` | Base delay (ms) for exponential backoff |
| `QueueCapacity` | `int` | `100` | Bounded channel capacity for queue consumer |
| `EventBusCapacity` | `int` | `1000` | Bounded channel capacity for event bus |

### Logging with Serilog

Serilog is pre-configured to write to:
- **Console** — Structured console output with timestamps

Customize in `appsettings.json`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning"
      }
    }
  }
}
```

### Dependency Injection

All services are registered in `Program.cs` with proper lifetimes:

```csharp
services.Configure<WorkerSettings>(context.Configuration.GetSection("WorkerSettings"));
services.AddScoped<IJobService, JobService>();
services.AddScoped<IRepository, InMemoryRepository>();
services.AddSingleton<IBackgroundTaskQueue>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<WorkerSettings>>();
    return new BackgroundTaskQueue(settings.Value.QueueCapacity);
});
services.AddSingleton<IEventBus>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<WorkerSettings>>();
    return new InMemoryEventBus(settings.Value.EventBusCapacity);
});
services.AddHostedService<ScheduledWorker>();
services.AddHostedService<QueueConsumerWorker>();
```

## 📚 Technologies & Packages

### Core Framework
- **.NET 9** — Latest .NET framework
- **C# 13** — Modern C# features
- **Microsoft.Extensions.Hosting 9.0** — Generic host for worker services

### Worker Patterns
- **BackgroundService** — Built-in `IHostedService` base class
- **System.Threading.Channels** — Bounded producer/consumer queues
- **System.Threading.Tasks.Dataflow 9.0** — TPL Dataflow for ETL pipelines

### Logging *(configurable)*
- **Serilog 3.1** — Structured logging with Console sink
- **Built-in .NET Logging** — Default logging

### Testing *(configurable)*
- **xUnit** or **NUnit** — Testing frameworks
- **FluentAssertions** — Fluent test assertions
- **Moq** — Mocking framework

### DevOps
- **Docker** — Containerization support
- **GitHub Actions** — CI/CD workflow

## 📦 NuGet Package

Key packages included:
- Microsoft.Extensions.Hosting
- Microsoft.Extensions.Logging.Abstractions
- Serilog / Serilog.Extensions.Hosting / Serilog.Sinks.Console
- System.Threading.Tasks.Dataflow

### Build & Publish Template

```powershell
cd templates/MyCompany.Worker.Template
nuget pack MyCompany.Worker.Template.nuspec -OutputDirectory nupkgs
dotnet new install ./nupkgs/MyCompany.Worker.Template.1.0.0.nupkg
```

## 🔍 Worker Pattern Comparison

| Aspect | Scheduled Jobs | Queue Consumer | Event Processor | ETL Pipeline |
|--------|---------------|----------------|-----------------|--------------|
| **Trigger** | Timer loop | Queue dequeue | Event subscription | Data source |
| **Concurrency** | `MaxConcurrency` | Single consumer | Single listener | Pipeline parallelism |
| **Technology** | `Task.Delay` | `Channel<T>` | `IEventBus` | TPL Dataflow |
| **Back-pressure** | N/A | Bounded channel | Bounded channel | Block linking |
| **Best For** | Batch jobs, sync | Background tasks | Domain events | Data processing |
| **Complexity** | Low | Low-Medium | Medium | High |
| **Testability** | Excellent | Excellent | Good | Excellent |

## 🎯 When to Use What?

### Choose **Scheduled Jobs** when:
- Running periodic batch processing (e.g., hourly data sync)
- Need simple timer-based execution
- Processing items from a database on a schedule
- Data cleanup or maintenance tasks

### Choose **Queue Consumer** when:
- Offloading work from a request pipeline
- Fire-and-forget background task processing
- Need producer/consumer pattern with back-pressure
- API enqueues work, worker processes it

### Choose **Event Processor** when:
- Implementing domain event handlers
- Need pub/sub pattern within the service
- Decoupling components via events
- Multiple handlers per event type

### Choose **ETL Pipeline** when:
- Processing data through multiple transformation steps
- Need parallel processing with controlled throughput
- Extract → Transform → Load workflows
- Complex data pipelines with branching/merging

## 🔄 Async Best Practices in Worker Services

| ❌ Anti-Pattern | ✅ Recommended |
|----------------|---------------|
| `.Result` or `.Wait()` on tasks | Always use `await` |
| `async void` methods | Use `async Task` |
| `Task.Run()` inside `BackgroundService` | Use built-in async pattern |
| `Thread.Sleep()` | Use `await Task.Delay()` |
| Ignoring `CancellationToken` | Pass it through everywhere |
| `new scope` in singleton | Use `IServiceScopeFactory` |
| Unbounded queues | Use bounded `Channel<T>` |

## 🆘 Troubleshooting

### Template Not Found

```powershell
# Uninstall and reinstall
dotnet new uninstall MyCompany.Worker.Template
dotnet new install .
```

### Build Errors

```powershell
# Clean and restore
dotnet clean
dotnet restore
dotnet build
```

### Template Syntax Errors
The template uses conditional compilation directives (`#if`, `#elif`, `#endif`). These are normal and will be resolved when you create a project from the template.

### Worker Stops Immediately
- Ensure at least one `AddHostedService<>` registration exists in `Program.cs`
- Check `appsettings.json` for valid configuration
- Verify `CancellationToken` is not being cancelled prematurely

### Channel Full / Back-pressure
- Increase `QueueCapacity` or `EventBusCapacity` in `appsettings.json`
- Check consumer throughput — ensure async operations complete efficiently
- Consider `BoundedChannelFullMode.Wait` vs `DropOldest` strategy

## 🔮 Future Enhancements

### Health Checks
- `Microsoft.Extensions.Diagnostics.HealthChecks` for liveness/readiness probes
- TCP health endpoint for Kubernetes/container orchestration
- Custom health checks per worker type (queue depth, event bus backlog, pipeline throughput)

### OpenTelemetry & Observability
- `OpenTelemetry.Extensions.Hosting` for distributed tracing
- `System.Diagnostics.ActivitySource` instrumentation in each worker
- Metrics export (job duration, queue depth, pipeline latency) to Prometheus/OTLP
- Structured log correlation with trace IDs across pipeline steps

### External Message Brokers
- RabbitMQ consumer via `RabbitMQ.Client` (replace in-memory `Channel<T>`)
- Azure Service Bus integration with `Azure.Messaging.ServiceBus`
- AWS SQS consumer with `AWSSDK.SQS`
- Apache Kafka consumer with `Confluent.Kafka`
- Dead Letter Queue (DLQ) routing for failed messages

### Resilience (Polly)
- Built-in `RetryHelper` provides exponential backoff with jitter out of the box
- For advanced scenarios, upgrade to `Microsoft.Extensions.Http.Resilience` or `Polly.Extensions`
- Configurable retry policies per worker type (exponential backoff, jitter)
- Circuit breaker for external dependency calls (database, message broker)

### Advanced Scheduling (Hangfire / Quartz.NET)
- `Hangfire` for persistent job queues with dashboard UI
- `Quartz.NET` for cron-based scheduling with persistence
- Distributed locking across multiple worker instances

### Additional Patterns
- `IHostedLifecycleService` (.NET 8+) for startup/shutdown hooks
- Outbox pattern for reliable event publishing with database transactions
- Saga/orchestration pattern for multi-step workflows with compensation
- Rate limiting with `System.Threading.RateLimiting` for throttled processing

### Infrastructure Options
- Azure Cosmos DB / PostgreSQL repository (conditional template parameter)
- Redis-backed persistent queue (replace in-memory `Channel<T>`)
- Distributed locking via Redis or SQL for safe concurrency
- Docker Compose with dependent services (Redis, RabbitMQ, SQL Server)

## 📞 Support

For issues and questions:
- Open an issue on GitHub
- Check QUICKSTART.md for step-by-step setup
- Review example projects

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is licensed under the MIT License.

## 🎓 Resources

- [.NET Worker Service Documentation](https://learn.microsoft.com/en-us/dotnet/core/extensions/workers)
- [.NET Template Documentation](https://learn.microsoft.com/en-us/dotnet/core/tools/custom-templates)
- [BackgroundService Class](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.backgroundservice)
- [System.Threading.Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
- [TPL Dataflow](https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/dataflow-task-parallel-library)
- [Clean Architecture by Uncle Bob](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Serilog Documentation](https://serilog.net/)

---

**Made with ❤️ using .NET 9**
