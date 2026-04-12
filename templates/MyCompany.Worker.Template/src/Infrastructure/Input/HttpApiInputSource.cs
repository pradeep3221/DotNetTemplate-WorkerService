#if (UseHttpInput)
using System.Net.Http.Json;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Input;

/// <summary>
/// Reads entities from an external REST API via HttpClient.
/// Configure the base URL via typed HttpClient registration in Program.cs.
/// </summary>
public class HttpApiInputSource : IInputSource<MyEntity>
{
    private readonly HttpClient _httpClient;

    public HttpApiInputSource(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<MyEntity>> ReadBatchAsync(int batchSize, CancellationToken cancellationToken)
    {
        var items = await _httpClient.GetFromJsonAsync<List<MyEntity>>(
            $"api/entities?pending=true&take={batchSize}", cancellationToken) ?? [];

        return items;
    }
}
#endif
