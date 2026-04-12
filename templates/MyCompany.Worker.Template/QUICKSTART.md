# Quick Start Guide

## 1. Install Template

```powershell
cd templates/MyCompany.Worker.Template
dotnet new install .
```

## 2. Create a Worker Project

### Minimal

```powershell
dotnet new worker-clean -n MyBackgroundWorker
cd MyBackgroundWorker
```

### Full Example (all adapters configurable)

```powershell
dotnet new worker-clean -n MyBackgroundWorker \
  --WorkerType All \
  --InputSource InMemory \
  --OutputSink InMemory \
  --MessageBroker InMemory \
  --EventBroker InMemory \
  --Logging Serilog \
  --TestingFramework xUnit \
  --IncludeDocker false \
  --IncludeGitHubActions false
cd MyBackgroundWorker
```

## 3. Configure Settings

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

If you choose non-in-memory adapters/brokers, also configure matching sections:

- `ConnectionStrings`
- `FileSource` / `FileSink`
- `HttpSource` / `HttpSink`
- `RabbitMq`
- `AzureServiceBus`
- `Kafka`

## 4. Build and Run

```powershell
dotnet restore
dotnet build
dotnet run --project src/Worker
```

## 5. Run Tests

```powershell
dotnet test
```

## 6. Useful Variants

```powershell
# Scheduled worker + DB input and file output
dotnet new worker-clean -n JobsDbToFile \
  --WorkerType Scheduled \
  --InputSource Database \
  --OutputSink FileSystem

# Queue consumer with RabbitMQ
dotnet new worker-clean -n QueueRabbit \
  --WorkerType QueueConsumer \
  --MessageBroker RabbitMQ

# Event processor with Kafka
dotnet new worker-clean -n EventsKafka \
  --WorkerType EventProcessor \
  --EventBroker Kafka
```

## 7. Uninstall Template

```powershell
dotnet new uninstall MyCompany.Worker.Template
```
