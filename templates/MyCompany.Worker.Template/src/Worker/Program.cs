using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
#if (UseSerilog)
using Serilog;
using WorkerService.Infrastructure.Logging;
#endif
using WorkerService.Application.Interfaces;
using WorkerService.Application.Services;
using WorkerService.Infrastructure.Repositories;
using WorkerService.Workers;
#if (UseQueueConsumer)
using WorkerService.Infrastructure.Queue;
#endif
#if (UseEventProcessing)
using WorkerService.Domain.Events;
using WorkerService.Infrastructure.EventHandlers;
#endif
#if (UseEtlPipeline)
using WorkerService.Application.Interfaces.Pipeline;
using WorkerService.Application.Services.Pipeline;
using WorkerService.Domain.Models;
#endif

#if (UseSerilog)
Log.Logger = SerilogConfiguration.CreateLogger();
#endif

IHost host = Host.CreateDefaultBuilder(args)
#if (UseSerilog)
    .UseSerilog()
#endif
    .ConfigureServices((context, services) =>
    {
        // Configuration
        services.Configure<WorkerSettings>(context.Configuration.GetSection("WorkerSettings"));

        // Application services
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IRepository, InMemoryRepository>();

#if (UseScheduledJobs)
        // Scheduled jobs worker
        services.AddHostedService<ScheduledWorker>();
#endif

#if (UseQueueConsumer)
        // Queue consumer
        services.AddSingleton<IBackgroundTaskQueue>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<WorkerSettings>>();
            return new BackgroundTaskQueue(settings.Value.QueueCapacity);
        });
        services.AddHostedService<QueueConsumerWorker>();
#endif

#if (UseEventProcessing)
        // Event processing
        services.AddSingleton<IEventBus>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<WorkerSettings>>();
            return new InMemoryEventBus(settings.Value.EventBusCapacity);
        });
        services.AddScoped<IEventHandler<OrderPlacedEvent>, OrderPlacedEventHandler>();
        services.AddHostedService<EventProcessorWorker>();
#endif

#if (UseEtlPipeline)
        // ETL Pipeline
        services.AddScoped(typeof(IPipelineBuilder<>), typeof(DataflowPipelineBuilder<>));
        services.AddHostedService<PipelineWorker>();
#endif
    })
    .Build();

await host.RunAsync();
