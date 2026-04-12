using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
#if (UseSerilog)
using Serilog;
using WorkerService.Infrastructure.Logging;
#endif
using WorkerService.Application.Interfaces;
using WorkerService.Application.Services;
using WorkerService.Domain.Models;
using WorkerService.Infrastructure.Input;
using WorkerService.Infrastructure.Output;
using WorkerService.Workers;
#if (UseDatabase)
using Microsoft.EntityFrameworkCore;
using WorkerService.Infrastructure.Persistence;
#endif
#if (UseQueueConsumer)
using WorkerService.Infrastructure.Queue;
#endif
#if (UseEventProcessing)
using WorkerService.Domain.Events;
using WorkerService.Infrastructure.EventHandlers;
using WorkerService.Infrastructure.EventBus;
#endif
#if (UseEtlPipeline)
using WorkerService.Application.Interfaces.Pipeline;
using WorkerService.Application.Services.Pipeline;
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

        // Input source
#if (UseInMemoryInput)
        services.AddSingleton<IInputSource<MyEntity>, InMemoryInputSource>();
#elif (UseDatabaseInput)
        services.AddScoped<IInputSource<MyEntity>, DatabaseInputSource>();
#elif (UseFileInput)
        services.AddScoped<IInputSource<MyEntity>, FileInputSource>();
#elif (UseHttpInput)
        services.AddHttpClient<IInputSource<MyEntity>, HttpApiInputSource>(client =>
            client.BaseAddress = new Uri(context.Configuration["HttpSource:BaseUrl"]!));
#endif

        // Output sink
#if (UseInMemoryOutput)
        services.AddSingleton<IOutputSink<MyEntity>, InMemoryOutputSink>();
#elif (UseDatabaseOutput)
        services.AddScoped<IOutputSink<MyEntity>, DatabaseOutputSink>();
#elif (UseFileOutput)
        services.AddScoped<IOutputSink<MyEntity>, FileOutputSink>();
#elif (UseHttpOutput)
        services.AddHttpClient<IOutputSink<MyEntity>, HttpApiOutputSink>(client =>
            client.BaseAddress = new Uri(context.Configuration["HttpSink:BaseUrl"]!));
#endif

#if (UseDatabase)
        // Entity Framework Core
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(context.Configuration.GetConnectionString("DefaultConnection")));
#endif

#if (UseScheduledJobs)
        // Scheduled jobs worker
        services.AddHostedService<ScheduledWorker>();
#endif

#if (UseQueueConsumer)
        // Queue consumer
#if (UseInMemoryQueue)
        services.AddSingleton<IBackgroundTaskQueue>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<WorkerSettings>>();
            return new BackgroundTaskQueue(settings.Value.QueueCapacity);
        });
#elif (UseRabbitMqQueue)
        services.AddSingleton<IBackgroundTaskQueue>(sp =>
            new RabbitMqTaskQueue(
                context.Configuration["RabbitMq:ConnectionString"]!,
                context.Configuration["RabbitMq:QueueName"]!));
#elif (UseServiceBusQueue)
        services.AddSingleton<IBackgroundTaskQueue>(sp =>
            new ServiceBusTaskQueue(
                context.Configuration["AzureServiceBus:ConnectionString"]!,
                context.Configuration["AzureServiceBus:QueueName"]!));
#endif
        services.AddHostedService<QueueConsumerWorker>();
#endif

#if (UseEventProcessing)
        // Event processing
#if (UseInMemoryEvents)
        services.AddSingleton<IEventBus>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<WorkerSettings>>();
            return new InMemoryEventBus(settings.Value.EventBusCapacity);
        });
#elif (UseRabbitMqEvents)
        services.AddSingleton<IEventBus>(sp =>
            new RabbitMqEventBus(
                context.Configuration["RabbitMq:ConnectionString"]!,
                context.Configuration["RabbitMq:ExchangeName"]!));
#elif (UseKafkaEvents)
        services.AddSingleton<IEventBus>(sp =>
            new KafkaEventBus(
                context.Configuration["Kafka:BootstrapServers"]!,
                context.Configuration["Kafka:Topic"]!,
                context.Configuration["Kafka:GroupId"]!));
#elif (UseServiceBusEvents)
        services.AddSingleton<IEventBus>(sp =>
            new ServiceBusEventBus(
                context.Configuration["AzureServiceBus:ConnectionString"]!,
                context.Configuration["AzureServiceBus:TopicName"]!,
                context.Configuration["AzureServiceBus:SubscriptionName"]!));
#endif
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
