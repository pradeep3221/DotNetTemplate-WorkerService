#if (UseHttpOutput)
using System.Net.Http.Json;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Output;

/// <summary>
/// Posts processed entities to an external REST API via HttpClient.
/// Configure the base URL via typed HttpClient registration in Program.cs.
/// </summary>
public class HttpApiOutputSink : IOutputSink<MyEntity>
{
    private readonly HttpClient _httpClient;

    public HttpApiOutputSink(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task WriteAsync(MyEntity item, CancellationToken cancellationToken)
    {
        item.IsProcessed = true;
        var response = await _httpClient.PostAsJsonAsync("api/entities", item, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
#endif
