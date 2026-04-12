# AI Toolkit Setup Guide for Worker Template

AI Toolkit operating configuration for this worker template.

## About This Folder

- `agents/` defines worker-template-specific agent behavior.
- `examples/` provides reusable prompts for common worker scenarios.

For a fast setup path, see `QUICKSTART.md`.

## Project Structure

```text
.aitk/
├── agents/
│   ├── worker-template-scaffold-agent.json
│   ├── worker-parameter-advisor-agent.json
│   └── worker-validation-agent.json
└── examples/
    └── example-prompts.md
.vscode/
└── aitk.json
```

## Usage Examples

### Example 1: Scaffold a Full Worker Project

Use AI Chat:

```text
@WorkerTemplateScaffoldAgent create a worker template command with:
- WorkerType: All
- InputSource: InMemory
- OutputSink: InMemory
- MessageBroker: InMemory
- EventBroker: InMemory
- Logging: Serilog
- TestingFramework: xUnit
- IncludeDocker: true
- IncludeGitHubActions: true
```

### Example 2: Get Parameter Recommendations

Use AI Chat:

```text
@WorkerParameterAdvisorAgent recommend parameters for:
- High throughput queue processing
- RabbitMQ integration
- At-least-once delivery
- JSON file export sink
- Strong test coverage
```

### Example 3: Validate a Generated Project

Use AI Chat:

```text
@WorkerValidationAgent validate this generated worker project:
- Run restore, build, tests
- Verify Dockerfile and GitHub workflow if enabled
- Return PASS/FAIL checklist and fixes
```

## Best Practices

1. Review generated commands and code before committing.
2. Start with one worker pattern, then expand to `All` if needed.
3. Keep adapters and brokers aligned with deployment environment.
4. Include tests and validation in every generation pass.
5. Iterate prompts to refine generated output quality.
