#if (UseFileInput)
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Input;

/// <summary>
/// Reads entities from a JSON file on disk.
/// Configure the input path via "FileSource:Path" in appsettings.json.
/// </summary>
public class FileInputSource : IInputSource<MyEntity>
{
    private readonly string _inputPath;

    public FileInputSource(IConfiguration configuration)
    {
        _inputPath = configuration["FileSource:Path"] ?? "data/input.json";
    }

    public async Task<IEnumerable<MyEntity>> ReadBatchAsync(int batchSize, CancellationToken cancellationToken)
    {
        if (!File.Exists(_inputPath))
            return Enumerable.Empty<MyEntity>();

        var json = await File.ReadAllTextAsync(_inputPath, cancellationToken);
        var items = JsonSerializer.Deserialize<List<MyEntity>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];

        return items.Where(e => !e.IsProcessed).Take(batchSize);
    }
}
#endif
