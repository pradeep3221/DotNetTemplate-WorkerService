# AI Toolkit Example Prompts (Worker Template)

## Scaffold Prompts

### Basic In-Memory Worker

```text
Generate a worker template command:
- WorkerType: Scheduled
- InputSource: InMemory
- OutputSink: InMemory
- MessageBroker: InMemory
- EventBroker: InMemory
- Logging: Default
- TestingFramework: xUnit
```

### Production Queue Consumer

```text
Generate a worker template command:
- WorkerType: QueueConsumer
- InputSource: Database
- OutputSink: Database
- MessageBroker: RabbitMQ
- EventBroker: Kafka
- Logging: Serilog
- TestingFramework: xUnit
- IncludeDocker: true
- IncludeGitHubActions: true
```

## Parameter Advisor Prompts

### Reliability-Focused Setup

```text
Recommend worker template parameters for:
- Burst traffic processing
- Retry and backpressure handling
- ServiceBus queue integration
- API output sink for downstream enrichment
```

### Cost-Optimized Setup

```text
Recommend minimal-cost parameters for:
- Moderate daily workload
- Easy local development
- Fast CI feedback
```

## Validation Prompts

### Full Validation

```text
Validate this generated project:
- Verify expected folders/files
- dotnet restore
- dotnet build
- dotnet test
- Check Dockerfile and workflow files if enabled
- Return PASS/FAIL checklist
```

### Failure Analysis

```text
Analyze build and test failures after scaffolding:
- Identify likely config mismatch
- Suggest exact fix commands
- Re-run order for verification
```
