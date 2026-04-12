# .NET Worker Service Template Scaffold Prompt

## Purpose

Use this prompt to scaffold a configurable .NET 9 Worker Service template with Clean Architecture.

## Core Capabilities

- Worker type selection: `All`, `Scheduled`, `QueueConsumer`, `EventProcessor`, `EtlPipeline`
- Input adapter selection: `InMemory`, `Database`, `FileSystem`, `RestApi`
- Output adapter selection: `InMemory`, `Database`, `FileSystem`, `RestApi`
- Queue broker selection: `InMemory`, `RabbitMQ`, `AzureServiceBus`
- Event broker selection: `InMemory`, `RabbitMQ`, `Kafka`, `AzureServiceBus`
- Logging selection: `Serilog` or `Default`
- Testing framework selection: `xUnit` or `NUnit`
- Optional Docker and GitHub Actions files

## Template Parameters

Required symbols in `.template.config/template.json`:

- `WorkerType`
- `InputSource`
- `OutputSink`
- `MessageBroker`
- `EventBroker`
- `Logging`
- `TestingFramework`
- `IncludeDocker`
- `IncludeGitHubActions`
- `skipRestore`

Computed symbols must include:

- `UseScheduledJobs`, `UseQueueConsumer`, `UseEventProcessing`, `UseEtlPipeline`
- `UseInMemoryInput`, `UseDatabaseInput`, `UseFileInput`, `UseHttpInput`
- `UseInMemoryOutput`, `UseDatabaseOutput`, `UseFileOutput`, `UseHttpOutput`
- `UseDatabase`
- `UseInMemoryQueue`, `UseRabbitMqQueue`, `UseServiceBusQueue`
- `UseInMemoryEvents`, `UseRabbitMqEvents`, `UseKafkaEvents`, `UseServiceBusEvents`
- `UseSerilog`

## Required Architecture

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
    Configuration/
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

## Service Contracts

- Replace repository-style read/write abstraction with:
  - `IInputSource<T>` for reads (`ReadBatchAsync`)
  - `IOutputSink<T>` for writes (`WriteAsync`)
- `JobService` and `PipelineWorker` must use `IInputSource<MyEntity>` and `IOutputSink<MyEntity>`.
- Event bus implementations belong in `Infrastructure/EventBus`.

## Conditional Dependencies

- Always include `Microsoft.Extensions.Hosting` and `Microsoft.Extensions.Logging.Abstractions`
- Add conditionally:
  - `System.Threading.Tasks.Dataflow` for ETL
  - `Microsoft.EntityFrameworkCore.SqlServer` when `UseDatabase`
  - `Microsoft.Extensions.Http` when `UseHttpInput` or `UseHttpOutput`
  - `RabbitMQ.Client` when `UseRabbitMqQueue` or `UseRabbitMqEvents`
  - `Azure.Messaging.ServiceBus` when `UseServiceBusQueue` or `UseServiceBusEvents`
  - `Confluent.Kafka` when `UseKafkaEvents`

## Program.cs Rules

- Register `IInputSource<MyEntity>` via `#if/#elif` chain based on selected input source
- Register `IOutputSink<MyEntity>` via `#if/#elif` chain based on selected output sink
- Register `IBackgroundTaskQueue` via `#if/#elif` chain under `UseQueueConsumer`
- Register `IEventBus` via `#if/#elif` chain under `UseEventProcessing`
- Register hosted workers only for selected worker types

## appsettings.json Rules

Always include `WorkerSettings` with:

- `IntervalSeconds`
- `MaxConcurrency`
- `BatchSize`
- `MaxRetries`
- `RetryBaseDelayMs`
- `QueueCapacity`
- `EventBusCapacity`

Conditionally include sections:

- `ConnectionStrings`
- `FileSource`, `FileSink`
- `HttpSource`, `HttpSink`
- `RabbitMq`
- `AzureServiceBus`
- `Kafka`

## Example Creation Commands

```powershell
dotnet new worker-clean -n MyWorker \
  --WorkerType All \
  --InputSource InMemory \
  --OutputSink InMemory \
  --MessageBroker InMemory \
  --EventBroker InMemory

dotnet new worker-clean -n QueueRabbit \
  --WorkerType QueueConsumer \
  --MessageBroker RabbitMQ

dotnet new worker-clean -n EventsKafka \
  --WorkerType EventProcessor \
  --EventBroker Kafka
```
