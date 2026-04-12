using Xunit;
using WorkerService.Application.Services.Pipeline;
using WorkerService.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace WorkerService.Tests.UnitTests;

public class DataflowPipelineBuilderTests
{
    [Fact]
    public async Task Build_ShouldExecuteAllStepsInOrder()
    {
        var logger = new NullLogger<DataflowPipelineBuilder<string>>();
        var builder = new DataflowPipelineBuilder<string>(logger);

        var pipeline = builder
            .AddStep(async (ctx, ct) =>
            {
                ctx.Data = "extracted";
                await Task.CompletedTask;
                return ctx;
            }, "Extract")
            .AddStep(async (ctx, ct) =>
            {
                ctx.Data = ctx.Data.ToUpperInvariant();
                await Task.CompletedTask;
                return ctx;
            }, "Transform")
            .AddStep(async (ctx, ct) =>
            {
                ctx.Metadata["loaded"] = true;
                await Task.CompletedTask;
                return ctx;
            }, "Load")
            .Build();

        var context = new PipelineContext<string>();
        var result = await pipeline(context, CancellationToken.None);

        Assert.False(result.IsFaulted);
        Assert.Equal("EXTRACTED", result.Data);
        Assert.Equal(3, result.ProcessedSteps.Count);
        Assert.Equal(new[] { "Extract", "Transform", "Load" }, result.ProcessedSteps);
        Assert.True((bool)result.Metadata["loaded"]);
    }

    [Fact]
    public async Task Build_ShouldStopOnFaultedStep()
    {
        var logger = new NullLogger<DataflowPipelineBuilder<string>>();
        var builder = new DataflowPipelineBuilder<string>(logger);

        var pipeline = builder
            .AddStep(async (ctx, ct) =>
            {
                ctx.IsFaulted = true;
                ctx.ErrorMessage = "Extract failed";
                await Task.CompletedTask;
                return ctx;
            }, "Extract")
            .AddStep(async (ctx, ct) =>
            {
                ctx.Data = "should not run";
                await Task.CompletedTask;
                return ctx;
            }, "Transform")
            .Build();

        var context = new PipelineContext<string>();
        var result = await pipeline(context, CancellationToken.None);

        Assert.True(result.IsFaulted);
        Assert.Equal("Extract failed", result.ErrorMessage);
        Assert.Single(result.ProcessedSteps);
    }
}
