#if (UseEtlPipeline)
using System.Threading.Tasks.Dataflow;
using Microsoft.Extensions.Logging;
using WorkerService.Application.Interfaces.Pipeline;
using WorkerService.Domain.Models;

namespace WorkerService.Application.Services.Pipeline;

public class DataflowPipelineBuilder<T> : IPipelineBuilder<T>
{
    private readonly ILogger _logger;
    private readonly List<(Func<PipelineContext<T>, CancellationToken, Task<PipelineContext<T>>> Step, string Name)> _steps = new();

    public DataflowPipelineBuilder(ILogger<DataflowPipelineBuilder<T>> logger)
    {
        _logger = logger;
    }

    public IPipelineBuilder<T> AddStep(
        Func<PipelineContext<T>, CancellationToken, Task<PipelineContext<T>>> step,
        string stepName)
    {
        _steps.Add((step, stepName));
        return this;
    }

    public Func<PipelineContext<T>, CancellationToken, Task<PipelineContext<T>>> Build()
    {
        return async (context, ct) =>
        {
            var current = context;

            foreach (var (step, name) in _steps)
            {
                if (current.IsFaulted)
                {
                    _logger.LogWarning("Pipeline faulted, skipping step: {StepName}", name);
                    break;
                }

                var transformBlock = new TransformBlock<PipelineContext<T>, PipelineContext<T>>(
                    async ctx =>
                    {
                        try
                        {
                            _logger.LogInformation("Executing pipeline step: {StepName}", name);
                            var result = await step(ctx, ct);
                            result.ProcessedSteps.Add(name);
                            return result;
                        }
                        catch (Exception ex)
                        {
                            ctx.IsFaulted = true;
                            ctx.ErrorMessage = $"Step '{name}' failed: {ex.Message}";
                            _logger.LogError(ex, "Pipeline step {StepName} failed.", name);
                            return ctx;
                        }
                    },
                    new ExecutionDataflowBlockOptions
                    {
                        CancellationToken = ct,
                        MaxDegreeOfParallelism = 1
                    });

                transformBlock.Post(current);
                transformBlock.Complete();
                current = await transformBlock.ReceiveAsync(ct);
            }

            return current;
        };
    }
}
#endif
