# Quick Start Guide

## 1. Install the Template

```bash
cd templates/MyCompany.Worker.Template
dotnet new install .
```

## 2. Create a New Worker Project

```bash
dotnet new worker-clean -n MyBackgroundWorker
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
    "RetryBaseDelayMs": 500
  }
}
```

## 4. Build and Run

```bash
cd src/Worker
dotnet run
```

## 5. Run Tests

```bash
dotnet test
```

## 6. Uninstall Template

```bash
dotnet new uninstall MyCompany.Worker.Template
```
