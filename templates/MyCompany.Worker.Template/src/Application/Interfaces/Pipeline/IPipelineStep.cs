#if (UseEtlPipeline)
using WorkerService.Domain.Models;

namespace WorkerService.Application.Interfaces.Pipeline;

public interface IPipelineStep<TIn, TOut>
{
    string Name { get; }
    Task<TOut> ExecuteAsync(TIn input, CancellationToken cancellationToken);
}
#endif
