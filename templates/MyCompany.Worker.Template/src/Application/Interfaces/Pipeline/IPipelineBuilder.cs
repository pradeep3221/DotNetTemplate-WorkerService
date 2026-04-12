#if (UseEtlPipeline)
using WorkerService.Domain.Models;

namespace WorkerService.Application.Interfaces.Pipeline;

public interface IPipelineBuilder<T>
{
    IPipelineBuilder<T> AddStep(Func<PipelineContext<T>, CancellationToken, Task<PipelineContext<T>>> step, string stepName);
    Func<PipelineContext<T>, CancellationToken, Task<PipelineContext<T>>> Build();
}
#endif
