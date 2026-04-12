using Microsoft.Extensions.Configuration;
using Serilog;

namespace WorkerService.Infrastructure.Logging;

public static class SerilogConfiguration
{
    public static Serilog.ILogger CreateLogger() =>
        new LoggerConfiguration()
            .WriteTo.Console()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "WorkerService")
            .CreateLogger();

    public static Serilog.ILogger CreateLogger(IConfiguration configuration) =>
        new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.WithProperty("Application", "WorkerService")
            .CreateLogger();
}
