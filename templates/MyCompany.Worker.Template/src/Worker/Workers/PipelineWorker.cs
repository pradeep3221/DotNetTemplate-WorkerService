#if (UseEtlPipeline)
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WorkerService.Application.Interfaces;
using WorkerService.Application.Interfaces.Pipeline;
using WorkerService.Domain.Models;

namespace WorkerService.Workers;

public class PipelineWorker : BackgroundService
{
    private readonly ILogger<PipelineWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly WorkerSettings _settings;

    public PipelineWorker(
        ILogger<PipelineWorker> logger,
        IServiceScopeFactory scopeFactory,
        IOptions<WorkerSettings> settings)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PipelineWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var inputSource = scope.ServiceProvider.GetRequiredService<IInputSource<MyEntity>>();
                var outputSink = scope.ServiceProvider.GetRequiredService<IOutputSink<MyEntity>>();
                var items = await inputSource.ReadBatchAsync(_settings.BatchSize, stoppingToken);
                var batch = items.ToList();

                if (batch.Count > 0)
                {
                    _logger.LogInformation("Processing {Count} items through pipeline.", batch.Count);

                    await Parallel.ForEachAsync(
                        batch,
                        new ParallelOptions
                        {
                            MaxDegreeOfParallelism = _settings.MaxConcurrency,
                            CancellationToken = stoppingToken
                        },
                        async (item, ct) =>
                        {
                            var pipelineBuilder = scope.ServiceProvider.GetRequiredService<IPipelineBuilder<MyEntity>>();
                            await RunPipelineForItemAsync(pipelineBuilder, outputSink, item, ct);
                        });
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in pipeline execution.");
            }

            await Task.Delay(TimeSpan.FromSeconds(_settings.IntervalSeconds), stoppingToken);
        }

        _logger.LogInformation("PipelineWorker stopped.");
    }

    private async Task RunPipelineForItemAsync(
        IPipelineBuilder<MyEntity> pipelineBuilder,
        IOutputSink<MyEntity> outputSink,
        MyEntity item,
        CancellationToken ct)
    {
        var pipeline = pipelineBuilder
            .AddStep(async (ctx, token) =>
            {
                ctx.Data = item;
                await Task.CompletedTask;
                return ctx;
            }, "Extract")
            .AddStep(async (ctx, token) =>
            {
                ctx.Data.Name = ctx.Data.Name.ToUpperInvariant();
                ctx.Metadata["TransformedAt"] = DateTimeOffset.UtcNow;
                await Task.CompletedTask;
                return ctx;
            }, "Transform")
            .AddStep(async (ctx, token) =>
            {
                await outputSink.WriteAsync(ctx.Data, token);
                return ctx;
            }, "Load")
            .Build();

        var context = new PipelineContext<MyEntity>();
        var result = await pipeline(context, ct);

        if (result.IsFaulted)
            _logger.LogWarning("Pipeline faulted for item {ItemId}: {Error}", item.Id, result.ErrorMessage);
        else
            _logger.LogInformation("Pipeline completed for item {ItemId}. Steps: {Steps}", item.Id, string.Join(" -> ", result.ProcessedSteps));
    }
}
#endif
