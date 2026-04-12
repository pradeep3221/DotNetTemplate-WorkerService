namespace WorkerService.Domain.Models;

public class PipelineContext<T>
{
    public T Data { get; set; } = default!;
    public Dictionary<string, object> Metadata { get; } = new();
    public List<string> ProcessedSteps { get; } = new();
    public bool IsFaulted { get; set; }
    public string? ErrorMessage { get; set; }
}
