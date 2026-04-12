# Quick Reference Guide

## Template Installation

```powershell
# Install from local directory
cd templates/MyCompany.Worker.Template
dotnet new install .

# Uninstall
dotnet new uninstall MyCompany.Worker.Template

# List installed templates
dotnet new list worker-clean
```

## Quick Start Examples

### 1. All Worker Types + Serilog (Kitchen Sink)
```powershell
dotnet new worker-clean -n MyWorker `
  --WorkerType All `
  --Logging Serilog `
  --TestingFramework xUnit `
  --IncludeDocker true `
  --IncludeGitHubActions true
```

### 2. Scheduled Jobs Only
```powershell
dotnet new worker-clean -n MyScheduler `
  --WorkerType Scheduled `
  --Logging Serilog
```

### 3. Queue Consumer Worker
```powershell
dotnet new worker-clean -n MyQueueProcessor `
  --WorkerType QueueConsumer `
  --Logging Serilog
```

### 4. Event Processing Worker
```powershell
dotnet new worker-clean -n MyEventProcessor `
  --WorkerType EventProcessor `
  --Logging Serilog
```

### 5. ETL Pipeline Worker (TPL Dataflow)
```powershell
dotnet new worker-clean -n MyEtlPipeline `
  --WorkerType EtlPipeline `
  --Logging Default
```

### 6. Production-Ready Setup
```powershell
dotnet new worker-clean -n ProductionWorker `
  --WorkerType All `
  --Logging Serilog `
  --TestingFramework xUnit `
  --IncludeDocker true `
  --IncludeGitHubActions true
```

## Post-Creation Steps

### 1. Build Solution
```powershell
cd MyWorker
dotnet restore
dotnet build
```

### 2. Run Application
```powershell
dotnet run --project src/Worker
```

### 3. Run Tests
```powershell
dotnet test
```

### 4. Docker Build & Run
```powershell
docker build -t myworker:latest .
docker run -d --name myworker myworker:latest
```

## Configuration

### appsettings.json — WorkerSettings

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

| Setting            | Description                              | Worker Types          |
|--------------------|------------------------------------------|-----------------------|
| `IntervalSeconds`  | Delay between scheduled runs             | Scheduled, Pipeline   |
| `MaxConcurrency`   | Max parallel tasks per batch             | Scheduled, Pipeline   |
| `BatchSize`        | Max items fetched per batch cycle        | Scheduled, Pipeline   |
| `MaxRetries`       | Retry attempts for transient failures    | Scheduled, Event      |
| `RetryBaseDelayMs` | Base delay (ms) for exponential backoff  | Scheduled, Event      |
| `QueueCapacity`    | Bounded channel capacity for task queue  | QueueConsumer         |
| `EventBusCapacity` | Bounded channel capacity for event bus   | EventProcessor        |

### Serilog Configuration
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" }
    ],
    "Enrich": [ "FromLogContext" ]
  }
}
```

## Template Parameters

| Parameter              | Values                                                       | Default    |
|------------------------|--------------------------------------------------------------|------------|
| `--WorkerType`         | `All`, `Scheduled`, `QueueConsumer`, `EventProcessor`, `EtlPipeline` | `All`      |
| `--Logging`            | `Serilog`, `Default`                                         | `Serilog`  |
| `--TestingFramework`   | `xUnit`, `NUnit`                                             | `xUnit`    |
| `--IncludeDocker`      | `true`, `false`                                              | `false`    |
| `--IncludeGitHubActions` | `true`, `false`                                            | `false`    |
| `--skipRestore`        | `true`, `false`                                              | `false`    |

## Worker Type Overview

| Worker Type      | Pattern               | Key Tech              | Use Case                               |
|------------------|-----------------------|-----------------------|----------------------------------------|
| **Scheduled**    | Timed loop            | `IServiceScopeFactory`| Batch jobs, periodic data sync         |
| **QueueConsumer**| Channel\<T\> consumer | `Channel<Func<>>`    | Background task offloading             |
| **EventProcessor** | Event-driven        | `IEventBus`, `IEventHandler<T>` | Domain event handling        |
| **EtlPipeline**  | Pipe-and-filter       | TPL Dataflow          | Data extraction, transformation, load  |

## Common Commands

### Testing
```powershell
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true

# Run unit tests only
dotnet test tests/UnitTests/WorkerService.UnitTests.csproj

# Run integration tests only
dotnet test tests/IntegrationTests/WorkerService.IntegrationTests.csproj
```

### Docker
```powershell
# Build image
docker build -t myworker:latest .

# Run container
docker run -d --name myworker myworker:latest

# View logs
docker logs -f myworker

# Stop and remove
docker stop myworker && docker rm myworker
```

## Project Structure

```
MyWorker/
├── MyService.sln
├── src/
│   ├── Application/
│   │   ├── Interfaces/
│   │   │   ├── IJobService.cs
│   │   │   ├── IRepository.cs
│   │   │   ├── IBackgroundTaskQueue.cs      (QueueConsumer)
│   │   │   ├── IEventBus.cs                 (EventProcessor)
│   │   │   ├── IEventHandler.cs             (EventProcessor)
│   │   │   └── Pipeline/
│   │   │       ├── IPipelineBuilder.cs       (EtlPipeline)
│   │   │       └── IPipelineStep.cs          (EtlPipeline)
│   │   └── Services/
│   │       ├── JobService.cs
│   │       ├── InMemoryEventBus.cs           (EventProcessor)
│   │       └── Pipeline/
│   │           └── DataflowPipelineBuilder.cs (EtlPipeline)
│   ├── Domain/
│   │   ├── Events/
│   │   │   ├── IntegrationEvent.cs
│   │   │   └── OrderPlacedEvent.cs           (EventProcessor)
│   │   └── Models/
│   │       ├── MyEntity.cs
│   │       └── PipelineContext.cs             (EtlPipeline)
│   ├── Infrastructure/
│   │   ├── EventHandlers/
│   │   │   └── OrderPlacedEventHandler.cs    (EventProcessor)
│   │   ├── Logging/
│   │   │   └── SerilogConfiguration.cs       (Serilog)
│   │   ├── Queue/
│   │   │   └── BackgroundTaskQueue.cs        (QueueConsumer)
│   │   └── Repositories/
│   │       └── InMemoryRepository.cs
│   ├── Shared/
│   │   ├── Configuration/
│   │   │   └── appsettings.json
│   │   ├── Constants/
│   │   │   └── Constants.cs
│   │   └── Helpers/
│   │       ├── Extensions.cs
│   │       └── RetryHelper.cs
│   └── Worker/
│       ├── Program.cs
│       ├── WorkerService.csproj
│       └── Workers/
│           ├── WorkerSettings.cs
│           ├── ScheduledWorker.cs             (Scheduled)
│           ├── QueueConsumerWorker.cs          (QueueConsumer)
│           ├── EventProcessorWorker.cs         (EventProcessor)
│           └── PipelineWorker.cs               (EtlPipeline)
├── tests/
│   ├── UnitTests/
│   │   ├── JobServiceTests.cs
│   │   ├── BackgroundTaskQueueTests.cs
│   │   ├── InMemoryEventBusTests.cs
│   │   ├── DataflowPipelineBuilderTests.cs
│   │   ├── ScheduledWorkerTests.cs
│   │   ├── QueueConsumerWorkerTests.cs
│   │   ├── EventProcessorWorkerTests.cs
│   │   ├── OrderPlacedEventHandlerTests.cs
│   │   ├── RetryHelperTests.cs
│   │   └── WorkerService.UnitTests.csproj
│   ├── IntegrationTests/
│   │   ├── RepositoryIntegrationTests.cs
│   │   └── WorkerService.IntegrationTests.csproj
│   └── Fixtures/
│       └── TestDataBuilder.cs
└── .template.config/
    └── template.json
```

> **Note:** Files annotated with a worker type (e.g., `(QueueConsumer)`) are only included when that worker type is selected or `--WorkerType All` is used.

## Adding a New Worker Pattern

1. **Create the worker** in `src/Worker/Workers/MyNewWorker.cs` extending `BackgroundService`
2. **Wrap with `#if`** directive: `#if (UseMyNewPattern)` / `#endif`
3. **Register in `Program.cs`** inside a matching `#if (UseMyNewPattern)` block
4. **Add interfaces/services** in `Application/` with the same conditional directive
5. **Update `template.json`** — add computed symbol and source modifier excludes
6. **Add tests** in `tests/UnitTests/`

## Troubleshooting

### Template Not Working
```powershell
dotnet new uninstall MyCompany.Worker.Template
cd templates/MyCompany.Worker.Template
dotnet new install .
dotnet new list worker-clean
```

### Build Errors
```powershell
dotnet clean
Remove-Item -Recurse -Force bin, obj
dotnet restore
dotnet build
```

### Worker Stops Immediately
Check that `WorkerSettings:IntervalSeconds` is set in `appsettings.json` and that `stoppingToken` is properly handled in your `ExecuteAsync` loop.

---

**Need more help?** Check the full [README.md](README.md) for detailed documentation.
