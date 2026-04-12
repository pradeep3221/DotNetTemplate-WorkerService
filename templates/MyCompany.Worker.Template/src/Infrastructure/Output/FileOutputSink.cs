#if (UseFileOutput)
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Output;

/// <summary>
/// Appends processed entities to a JSON file on disk.
/// Configure the output path via "FileSink:Path" in appsettings.json.
/// </summary>
public class FileOutputSink : IOutputSink<MyEntity>
{
    private readonly string _outputPath;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public FileOutputSink(IConfiguration configuration)
    {
        _outputPath = configuration["FileSink:Path"] ?? "data/output.json";
    }

    public async Task WriteAsync(MyEntity item, CancellationToken cancellationToken)
    {
        item.IsProcessed = true;

        var directory = Path.GetDirectoryName(_outputPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        List<MyEntity> existing = [];
        if (File.Exists(_outputPath))
        {
            var json = await File.ReadAllTextAsync(_outputPath, cancellationToken);
            existing = JsonSerializer.Deserialize<List<MyEntity>>(json, JsonOptions) ?? [];
        }

        existing.Add(item);
        var output = JsonSerializer.Serialize(existing, JsonOptions);
        await File.WriteAllTextAsync(_outputPath, output, cancellationToken);
    }
}
#endif
