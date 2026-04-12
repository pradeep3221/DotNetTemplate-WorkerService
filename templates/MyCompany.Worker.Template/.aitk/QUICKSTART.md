# Quick Start for .aitk (Worker Template)

This folder contains AI Toolkit configuration and worker-template agents.

## Prerequisites

- VS Code
- Microsoft AI Toolkit extension

## 5-Minute Setup

1. Ensure AI Toolkit config exists in workspace:

- `.vscode/aitk.json`

2. Open AI chat and invoke one of the agents:

- `@WorkerTemplateScaffoldAgent`
- `@WorkerParameterAdvisorAgent`
- `@WorkerValidationAgent`

3. Try a prompt:

```text
@WorkerTemplateScaffoldAgent generate a command for an EventProcessor with Kafka event bus and Serilog
```

## What You Can Generate

- Template creation commands (`dotnet new worker-clean ...`)
- Parameter recommendations with tradeoffs
- Validation checklists for generated projects

## Troubleshooting

- If an agent does not respond, verify `.vscode/aitk.json` paths.
- If names are not recognized, restart VS Code and reopen chat.
- Keep prompts specific: include worker type, adapter, broker, logging, and tests.
