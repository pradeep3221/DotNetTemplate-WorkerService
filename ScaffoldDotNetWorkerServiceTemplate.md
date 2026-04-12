# .NET Worker Service Template Scaffold Prompt (Configurable Worker Types & Tech Stack)

## Overview

This prompt instructs **GitHub Copilot** to scaffold a **configurable .NET Worker Service project template**.
It supports multiple worker patterns for non-HTTP background processing: scheduled jobs, queue consumers, event processors, and ETL pipelines.
It's designed to serve as a **future-proof, reusable baseline** for enterprise-grade background services.

### Distribution Options
- NuGet package
- .NET Core project template
- GitHub template

### References
- [Tutorial: Create a project template](https://learn.microsoft.com/en-us/dotnet/core/tutorials/cli-templates-create-project-template)
- [dotnet/templating](https://github.com/dotnet/templating)
- [Implement background tasks with IHostedService and BackgroundService](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/multi-container-microservice-net-applications/background-tasks-with-ihostedservice)
- [System.Threading.Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
- [TPL Dataflow](https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/dataflow-task-parallel-library)

---

## Goals

Generate a **.NET Worker Service solution** with:
- **Configurable worker type** (Scheduled Jobs, Queue Consumer, Event Processor, ETL Pipeline, or All)
- **Clean Architecture** layering (Application, Domain, Infrastructure, Shared, Worker)
- **Full testing setup with fixtures** (unit, integration, builders)
- **Production-ready patterns** (structured logging, DI with scoped services, `IOptions<T>` configuration, health checks)

---

## Worker Type Options

At project creation, **prompt the developer to choose one** of the following worker types (or All):

### 1. **Scheduled Jobs** (`--WorkerType Scheduled`)

**Best for:** Periodic batch processing, timed data synchronization, recurring cleanup tasks

**Pattern:** Timed-loop `BackgroundService` with `IServiceScopeFactory` for scoped DI resolution

**Key classes:**
- `ScheduledWorker` — loops on `WorkerSettings.IntervalSeconds`, resolves `IJobService` per iteration
- `JobService` — semaphore-throttled parallel task processing
- `WorkerSettings` — `IOptions<T>` POCO with `IntervalSeconds`, `MaxConcurrency`

### 2. **Queue Consumer** (`--WorkerType QueueConsumer`)

**Best for:** Background task offloading, fire-and-forget work items, producer/consumer decoupling

**Pattern:** `Channel<T>`-backed bounded queue with consumer `BackgroundService`

**Key classes:**
- `QueueConsumerWorker` — dequeues `Func<IServiceProvider, CancellationToken, Task>` work items
- `IBackgroundTaskQueue` / `BackgroundTaskQueue` — bounded `Channel<T>` implementation
- Other services enqueue work; the worker processes asynchronously

### 3. **Event Processor** (`--WorkerType EventProcessor`)

**Best for:** Domain event handling, in-memory pub/sub, integration event processing

**Pattern:** `Channel<IntegrationEvent>` event bus with reflection-based handler dispatch

**Key classes:**
- `EventProcessorWorker` — consumes from `IEventBus`, dispatches to `IEventHandler<TEvent>`
- `IEventBus` / `InMemoryEventBus` — bounded `Channel<IntegrationEvent>` publish/consume
- `IEventHandler<TEvent>` — generic handler interface, resolved from DI per event type
- `IntegrationEvent` — abstract base class with `Id`, `OccurredOn`, `EventType`
- `OrderPlacedEvent` — sample event implementation
- `OrderPlacedEventHandler` — sample handler

### 4. **ETL Pipeline** (`--WorkerType EtlPipeline`)

**Best for:** Data extraction/transformation/loading, pipe-and-filter processing chains

**Pattern:** TPL Dataflow `TransformBlock` pipeline built via fluent `IPipelineBuilder<T>`

**Key classes:**
- `PipelineWorker` — builds Extract -> Transform -> Load pipeline each iteration
- `IPipelineBuilder<T>` / `DataflowPipelineBuilder<T>` — fluent pipeline construction with `TransformBlock`
- `PipelineContext<T>` — carries `Data`, `Metadata`, `ProcessedSteps`, `IsFaulted`, `ErrorMessage`
- `IPipelineStep<TIn, TOut>` — typed step interface

---

## Architecture

All worker types share a **single Clean Architecture** structure:

```
MyCompany.Worker.Template/
├── .template.config/
│   └── template.json
├── MyService.sln
├── src/
│   ├── Application/
│   │   ├── Interfaces/
│   │   │   ├── IJobService.cs
│   │   │   ├── IRepository.cs
│   │   │   ├── IBackgroundTaskQueue.cs          (#if UseQueueConsumer)
│   │   │   ├── IEventBus.cs                     (#if UseEventProcessing)
│   │   │   ├── IEventHandler.cs                 (#if UseEventProcessing)
│   │   │   └── Pipeline/
│   │   │       ├── IPipelineBuilder.cs           (#if UseEtlPipeline)
│   │   │       └── IPipelineStep.cs              (#if UseEtlPipeline)
│   │   └── Services/
│   │       ├── JobService.cs
│   │       ├── InMemoryEventBus.cs               (#if UseEventProcessing)
│   │       └── Pipeline/
│   │           └── DataflowPipelineBuilder.cs    (#if UseEtlPipeline)
│   ├── Domain/
│   │   ├── Events/
│   │   │   ├── IntegrationEvent.cs
│   │   │   └── OrderPlacedEvent.cs               (#if UseEventProcessing)
│   │   └── Models/
│   │       ├── MyEntity.cs
│   │       └── PipelineContext.cs                 (#if UseEtlPipeline)
│   ├── Infrastructure/
│   │   ├── EventHandlers/
│   │   │   └── OrderPlacedEventHandler.cs        (#if UseEventProcessing)
│   │   ├── Logging/
│   │   │   └── SerilogConfiguration.cs           (#if UseSerilog)
│   │   ├── Queue/
│   │   │   └── BackgroundTaskQueue.cs            (#if UseQueueConsumer)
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
│           ├── ScheduledWorker.cs                 (#if UseScheduledJobs)
│           ├── QueueConsumerWorker.cs              (#if UseQueueConsumer)
│           ├── EventProcessorWorker.cs             (#if UseEventProcessing)
│           └── PipelineWorker.cs                   (#if UseEtlPipeline)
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
├── .editorconfig
├── .gitignore
├── .dockerignore
├── Dockerfile                                     (--IncludeDocker)
├── .github/workflows/dotnet.yml                   (--IncludeGitHubActions)
├── README.md
└── QUICKSTART.md
```

---

## Key Highlights

| Area                   | Purpose                                                                                         |
|------------------------|-------------------------------------------------------------------------------------------------|
| **.template.config/**  | Contains `template.json` defining `dotnet new` parameters (WorkerType, Logging, etc.)           |
| **src/Application/**   | Interfaces and services: `IJobService`, `IBackgroundTaskQueue`, `IEventBus`, `IPipelineBuilder` |
| **src/Domain/**        | Core entities, events, pipeline context — no external dependencies                              |
| **src/Infrastructure/**| Concrete implementations: repositories, queue, event handlers, logging                          |
| **src/Shared/**        | Cross-cutting: configuration, constants, helpers                                                |
| **src/Worker/**        | Host entry point (`Program.cs`) and `BackgroundService` implementations                         |
| **tests/**             | Unit tests, integration tests, fixtures/builders                                                |

---

## Configuration Options

At template instantiation time, **prompt the developer to choose**:

### Worker Type
| Option             | Description                                            | Use Case                                    |
|--------------------|--------------------------------------------------------|---------------------------------------------|
| **All**            | Include all four worker patterns                       | Full template with every pattern available   |
| **Scheduled**      | Timed-loop `BackgroundService`                         | Batch jobs, periodic sync, cleanup tasks     |
| **QueueConsumer**  | `Channel<T>` bounded queue consumer                    | Fire-and-forget task processing              |
| **EventProcessor** | In-memory event bus + handler dispatch                 | Domain event handling, pub/sub               |
| **EtlPipeline**    | TPL Dataflow pipe-and-filter pipeline                  | Data extraction, transformation, loading     |

### Logging
| Option      | Description                     | Use Case                          |
|-------------|---------------------------------|-----------------------------------|
| **Serilog** | Structured logging with Serilog | Production-grade structured logs  |
| **Default** | Built-in .NET logging           | Simple scenarios, minimal setup   |

### Testing Framework
| Option    | Description                          |
|-----------|--------------------------------------|
| **xUnit** | Modern, extensible testing framework |
| **NUnit** | Traditional, attribute-based testing |

### Boolean Options
| Option                  | Description                          |
|-------------------------|--------------------------------------|
| **IncludeDocker**       | Add Dockerfile and .dockerignore     |
| **IncludeGitHubActions**| Add GitHub Actions CI/CD workflow    |

---

## Template Usage

### Installation
```powershell
# Install template locally
cd templates/MyCompany.Worker.Template
dotnet new install .

# Install from NuGet (future)
dotnet new install MyCompany.Worker.Template

# Verify installation
dotnet new list worker-clean
```

### Create New Project
```powershell
# All worker types with Serilog
dotnet new worker-clean -n MyWorker `
  --WorkerType All `
  --Logging Serilog `
  --TestingFramework xUnit `
  --IncludeDocker true `
  --IncludeGitHubActions true

# Just a scheduled job worker
dotnet new worker-clean -n MyScheduler `
  --WorkerType Scheduled `
  --Logging Default

# Queue consumer only
dotnet new worker-clean -n MyQueueWorker `
  --WorkerType QueueConsumer

# ETL pipeline only
dotnet new worker-clean -n MyPipeline `
  --WorkerType EtlPipeline `
  --Logging Serilog
```

### Template Parameters
| Parameter                | Type   | Values                                                               | Default    |
|--------------------------|--------|----------------------------------------------------------------------|------------|
| `WorkerType`             | choice | `All`, `Scheduled`, `QueueConsumer`, `EventProcessor`, `EtlPipeline` | `All`      |
| `Logging`                | choice | `Serilog`, `Default`                                                 | `Serilog`  |
| `TestingFramework`       | choice | `xUnit`, `NUnit`                                                     | `xUnit`    |
| `IncludeDocker`          | bool   | `true`, `false`                                                      | `false`    |
| `IncludeGitHubActions`   | bool   | `true`, `false`                                                      | `false`    |
| `skipRestore`            | bool   | `true`, `false`                                                      | `false`    |

All choices cascade to: NuGet package references, `#if` conditional code blocks, DI registrations in `Program.cs`, file inclusion/exclusion, and configuration sections.

---

## Configuration & Features

All generated projects include:
- **.NET 9+ Worker Service** (`Microsoft.NET.Sdk.Worker`)
- **Clean Architecture** layering with `<Compile Include>` linking across projects
- **`IOptions<WorkerSettings>`** configuration binding from `appsettings.json`
- **`IServiceScopeFactory`** for proper scoped DI in singleton `BackgroundService` instances
- **Structured logging** (Serilog or built-in, configurable)
- **Bounded `Channel<T>`** for queue consumer and event bus patterns
- **TPL Dataflow** (`System.Threading.Tasks.Dataflow`) for ETL pipeline pattern
- **Unit + Integration Tests + Fixtures** with shared `TestDataBuilder`
- **`DefineConstants`** in `.csproj` so all `#if` blocks compile during development

### Configurable Components (via `#if` directives)

| Component                | Conditional Symbol     | Included When                                |
|--------------------------|------------------------|----------------------------------------------|
| `ScheduledWorker`        | `UseScheduledJobs`     | `WorkerType == Scheduled` or `All`           |
| `QueueConsumerWorker`    | `UseQueueConsumer`     | `WorkerType == QueueConsumer` or `All`       |
| `EventProcessorWorker`   | `UseEventProcessing`   | `WorkerType == EventProcessor` or `All`      |
| `PipelineWorker`         | `UseEtlPipeline`       | `WorkerType == EtlPipeline` or `All`         |
| `SerilogConfiguration`   | `UseSerilog`           | `Logging == Serilog`                         |

---

## Example `appsettings.json`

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
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  }
}
```

---

## Developer Experience

- Auto-generated: `README.md`, `QUICKSTART.md`, `.editorconfig`, `.gitignore`
- Global `using` statements via `ImplicitUsings`
- Example `JobService` with semaphore-throttled concurrency and retry logic
- Example `InMemoryRepository` with in-memory data for quick prototyping
- Clean `Program.cs` with conditional DI registration blocks
- All emitted projects are immediately buildable with no manual edits

---

## Testing & Fixtures

### Unit Tests
- **xUnit** (default) or **NUnit** (configurable)
- Focus: `JobService`, `BackgroundTaskQueue`, `InMemoryEventBus`, `DataflowPipelineBuilder`
- Uses `NullLogger<T>` and `Options.Create()` for isolated testing

### Integration Tests
- Focus: Repository behavior, end-to-end data flow
- `InMemoryRepository` tested with in-memory entity list

### Fixtures

Located under `tests/Fixtures/`:
- `TestDataBuilder` — reusable `MyEntity` builder with fluent `CreateEntity()` and `CreateEntities(count)`

---

## Copilot Scaffolding Instructions

When generating or extending the template:

### 1. **Template Structure Requirements**
1. The template uses a **single Clean Architecture layout** (not multiple architecture roots like the WebAPI template).
2. Define all parameters, symbols, and conditional logic in `.template.config/template.json`.
3. In **C# source files** use standard preprocessor directives: `#if (SYMBOL)`, `#endif` for conditional code blocks.
4. In **XML files** (`.csproj`) use the .NET template engine comment syntax: `<!--#if (Condition) -->`, `<!--#endif -->`.
5. Use `modifiers` in `template.json` to exclude files based on selected worker type:
   ```json
   "modifiers": [
     { "condition": "(!UseScheduledJobs)", "exclude": ["src/Worker/Workers/ScheduledWorker.cs"] },
     { "condition": "(!UseQueueConsumer)", "exclude": ["src/Worker/Workers/QueueConsumerWorker.cs", "src/Application/Interfaces/IBackgroundTaskQueue.cs", "src/Infrastructure/Queue/**"] },
     { "condition": "(!UseEventProcessing)", "exclude": ["src/Worker/Workers/EventProcessorWorker.cs", "src/Application/Interfaces/IEventBus.cs", "src/Application/Interfaces/IEventHandler.cs", "src/Application/Services/InMemoryEventBus.cs", "src/Domain/Events/OrderPlacedEvent.cs", "src/Infrastructure/EventHandlers/**"] },
     { "condition": "(!UseEtlPipeline)", "exclude": ["src/Worker/Workers/PipelineWorker.cs", "src/Application/Interfaces/Pipeline/**", "src/Application/Services/Pipeline/**", "src/Domain/Models/PipelineContext.cs"] },
     { "condition": "(!UseSerilog)", "exclude": ["src/Infrastructure/Logging/**"] }
   ]
   ```
6. Add `<DefineConstants>` in `.csproj` files so all `#if` blocks compile during development:
   ```xml
   <DefineConstants>$(DefineConstants);UseSerilog;UseScheduledJobs;UseQueueConsumer;UseEventProcessing;UseEtlPipeline</DefineConstants>
   ```
7. Ensure every emitted project is buildable without manual edits.

### 2. **Parameters (symbols in template.json)**
Each becomes a `symbol` with `type: "parameter"` (choice or bool) or `type: "computed"`:

- `WorkerType`: `All` | `Scheduled` | `QueueConsumer` | `EventProcessor` | `EtlPipeline`
- `Logging`: `Serilog` | `Default`
- `TestingFramework`: `xUnit` | `NUnit`
- `IncludeDocker`: `true` | `false`
- `IncludeGitHubActions`: `true` | `false`

**Computed symbols** derived from `WorkerType`:
- `UseScheduledJobs` = `WorkerType == "All" || WorkerType == "Scheduled"`
- `UseQueueConsumer` = `WorkerType == "All" || WorkerType == "QueueConsumer"`
- `UseEventProcessing` = `WorkerType == "All" || WorkerType == "EventProcessor"`
- `UseEtlPipeline` = `WorkerType == "All" || WorkerType == "EtlPipeline"`
- `UseSerilog` = `Logging == "Serilog"`

### 3. **Generate Worker-Type-Specific Code**
- **Scheduled:** `ScheduledWorker` + `JobService` + `WorkerSettings`
- **QueueConsumer:** `QueueConsumerWorker` + `IBackgroundTaskQueue` + `BackgroundTaskQueue`
- **EventProcessor:** `EventProcessorWorker` + `IEventBus` + `InMemoryEventBus` + `IEventHandler<T>` + sample event/handler
- **EtlPipeline:** `PipelineWorker` + `IPipelineBuilder<T>` + `DataflowPipelineBuilder<T>` + `PipelineContext<T>`

### 4. **Configure Dependencies Based on Choices**
- Add `Serilog`, `Serilog.Extensions.Hosting`, `Serilog.Sinks.Console` conditionally
- Add `System.Threading.Tasks.Dataflow` conditionally for ETL pipeline
- `Microsoft.Extensions.Hosting` and `Microsoft.Extensions.Logging.Abstractions` always included

### 5. **Generate Complete, Working Code**
- No placeholders or `TODO` comments (except sample handler guidance)
- Fully functional `Program.cs` with conditional DI registration
- Working `BackgroundService` implementations with proper cancellation handling
- Complete repository and service implementations
- Functional tests for each component
- Proper `IServiceScopeFactory` usage in all workers (singleton -> scoped resolution)

### 6. **Add Configuration Files**
- `appsettings.json` with `WorkerSettings` section and logging configuration
- `WorkerSettings` POCO with conditional properties per worker type

### 7. **Include DevOps Files** (if selected)
- `Dockerfile` for containerization
- `.github/workflows/dotnet.yml` for CI/CD

### 8. **Generate Documentation**
- `README.md` with architecture and worker type explanation
- `QUICKSTART.md` with install, create, and run commands

---

## Usage (in VS Code with Copilot)

After adding this file:

1. Open **Copilot Chat**
2. Reference this file to guide generation
3. Copilot will scaffold or extend the worker template accordingly

Example dialogue:

```
Copilot: Choose worker type -> [1] All [2] Scheduled [3] QueueConsumer [4] EventProcessor [5] EtlPipeline
User: 1
Copilot: Choose logging -> [1] Serilog [2] Default
User: 1
Copilot: Include Docker? -> [1] Yes [2] No
User: 1
```

Then Copilot generates the appropriate solution.

---

## Optional Future Enhancements

- Add health checks endpoint (`/health`) for container orchestration liveness probes
- Add OpenTelemetry tracing and metrics
- Add external message broker support (RabbitMQ, Azure Service Bus)
- Add Polly retry/circuit-breaker policies for resilient workers
- Add Hangfire or Quartz.NET integration for advanced scheduling
- Add persistent queue backing (Redis, SQL) instead of in-memory `Channel<T>`
- Extend template with Azure Cosmos DB repository option
- Add `IHostedLifecycleService` (.NET 8+) for startup/shutdown hooks

---

This prompt creates a **flexible, configurable .NET Worker Service starter kit** following Clean Architecture principles.

---

## Simple Prompt

```
Create a .NET Worker Service solution template which prompts developers for:

- Worker type: Scheduled Jobs, Queue Consumer, Event Processor, ETL Pipeline, or All
- Logging: Serilog or Default
- Testing framework: xUnit or NUnit
- Docker support (Dockerfile + .dockerignore)
- GitHub Actions CI/CD workflow

Requirements:
- Use dotnet template configuration (template.json) with #if conditional directives
- Clean Architecture: Application, Domain, Infrastructure, Shared, Worker layers
- BackgroundService base class with IServiceScopeFactory for scoped DI
- Channel<T> for queue consumer and event bus patterns
- TPL Dataflow for ETL pipeline pattern
- IOptions<WorkerSettings> for configuration binding
- Unit and integration tests with fixtures
- Generated solution should build and run immediately after creation
```

---

## Usage
```bash
# Install template
cd templates/MyCompany.Worker.Template
dotnet new install .

# Create projects with different worker types
dotnet new worker-clean -n MyWorker --WorkerType All
dotnet new worker-clean -n MyScheduler --WorkerType Scheduled
dotnet new worker-clean -n MyQueueWorker --WorkerType QueueConsumer
dotnet new worker-clean -n MyEventWorker --WorkerType EventProcessor
dotnet new worker-clean -n MyPipeline --WorkerType EtlPipeline
```