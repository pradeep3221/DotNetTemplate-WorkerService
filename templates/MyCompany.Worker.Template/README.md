# .NET 9 Worker Service Template

A production-ready .NET 9 Worker Service template using Clean Architecture and configurable worker patterns.

## AI Toolkit Guide

For AI Toolkit setup, agent usage, and worker prompt examples, see:

- `.aitk/QUICKSTART.md`
- `.aitk/README.md`
- `.aitk/examples/example-prompts.md`

## What This Template Supports

- Worker patterns: `Scheduled`, `QueueConsumer`, `EventProcessor`, `EtlPipeline`, or `All`
- Input adapters: `InMemory`, `Database`, `FileSystem`, `RestApi`
- Output adapters: `InMemory`, `Database`, `FileSystem`, `RestApi`
- Queue brokers: `InMemory`, `RabbitMQ`, `AzureServiceBus`
- Event brokers: `InMemory`, `RabbitMQ`, `Kafka`, `AzureServiceBus`
- Logging options: `Serilog` or `Default`
- Test framework: `xUnit` or `NUnit`
- Optional Dockerfile and GitHub Actions workflow

## Install

```powershell
dotnet new install MyCompany.Worker.Template
```

Or from local source:

```powershell
cd templates/MyCompany.Worker.Template
dotnet new install .
```

## Create a Project

```powershell
dotnet new worker-clean -n MyWorker \
  --WorkerType All \
  --InputSource InMemory \
  --OutputSink InMemory \
  --MessageBroker InMemory \
  --EventBroker InMemory \
  --Logging Serilog \
  --TestingFramework xUnit
```

## Template Parameters

| Parameter | Options | Default |
|---|---|---|
| `--WorkerType` | `All`, `Scheduled`, `QueueConsumer`, `EventProcessor`, `EtlPipeline` | `All` |
| `--InputSource` | `InMemory`, `Database`, `FileSystem`, `RestApi` | `InMemory` |
| `--OutputSink` | `InMemory`, `Database`, `FileSystem`, `RestApi` | `InMemory` |
| `--MessageBroker` | `InMemory`, `RabbitMQ`, `AzureServiceBus` | `InMemory` |
| `--EventBroker` | `InMemory`, `RabbitMQ`, `Kafka`, `AzureServiceBus` | `InMemory` |
| `--Logging` | `Serilog`, `Default` | `Serilog` |
| `--TestingFramework` | `xUnit`, `NUnit` | `xUnit` |
| `--IncludeDocker` | `true`, `false` | `false` |
| `--IncludeGitHubActions` | `true`, `false` | `false` |
| `--skipRestore` | `true`, `false` | `false` |

## Project Structure

```text
src/
  Application/
    Interfaces/
      IJobService.cs
      IInputSource.cs
      IOutputSink.cs
      IBackgroundTaskQueue.cs
      IEventBus.cs
      IEventHandler.cs
      Pipeline/
    Services/
      JobService.cs
      Pipeline/
  Domain/
    Events/
    Models/
  Infrastructure/
    Input/
    Output/
    Queue/
    EventBus/
    EventHandlers/
    Persistence/
    Logging/
  Shared/
    Configuration/appsettings.json
    Helpers/
  Worker/
    Program.cs
    WorkerService.csproj
    Workers/
tests/
  UnitTests/
  IntegrationTests/
  Fixtures/
```

## App Settings

`WorkerSettings` controls runtime behavior:

- `IntervalSeconds`
- `MaxConcurrency`
- `BatchSize`
- `MaxRetries`
- `RetryBaseDelayMs`
- `QueueCapacity`
- `EventBusCapacity`

Additional sections are conditionally included based on chosen adapters and brokers:

- `ConnectionStrings`
- `FileSource`
- `FileSink`
- `HttpSource`
- `HttpSink`
- `RabbitMq`
- `AzureServiceBus`
- `Kafka`

## Build and Test

```powershell
dotnet build
dotnet test
```
