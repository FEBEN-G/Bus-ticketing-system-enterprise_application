using BuildingBlocks.Infrastructure.Inbox;
using BuildingBlocks.Infrastructure.Messaging;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace BuildingBlocks.Infrastructure;

public static class MessagingServiceCollectionExtensions
{
    /// <summary>
    /// Registers the shared RabbitMQ connection, event bus and the inbox store
    /// bound to the service's DbContext.
    /// </summary>
    public static IServiceCollection AddRabbitMqMessaging<TDbContext>(
        this IServiceCollection services,
        IConfiguration configuration)
        where TDbContext : DbContext
    {
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.AddSingleton<IRabbitMqConnectionAccessor, RabbitMqConnectionAccessor>();
        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddScoped<IInboxStore, InboxStore<TDbContext>>();

        return services;
    }

    /// <summary>
    /// Registers the Quartz-based transactional outbox processor for the service's DbContext.
    /// </summary>
    public static IServiceCollection AddOutboxProcessing<TDbContext>(
        this IServiceCollection services,
        Action<OutboxOptions<TDbContext>>? configure = null)
        where TDbContext : DbContext
    {
        var options = new OutboxOptions<TDbContext>();
        configure?.Invoke(options);
        services.Configure<OutboxOptions<TDbContext>>(o =>
        {
            o.ExchangeName = options.ExchangeName;
            o.BatchSize = options.BatchSize;
            o.MaxRetryCount = options.MaxRetryCount;
            o.PollingIntervalSeconds = options.PollingIntervalSeconds;
            o.PublishToMediatR = options.PublishToMediatR;
            foreach (var (eventType, routingKey) in options.RoutingKeys)
            {
                o.RoutingKeys[eventType] = routingKey;
            }
        });

        services.AddQuartz(configureQuartz =>
        {
            var jobKey = new JobKey($"outbox-{typeof(TDbContext).Name}");

            configureQuartz.AddJob<ProcessOutboxMessagesJob<TDbContext>>(job =>
                job.WithIdentity(jobKey));

            configureQuartz.AddTrigger(trigger =>
                trigger.ForJob(jobKey)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(options.PollingIntervalSeconds).RepeatForever()));
        });

        services.AddQuartzHostedService(quartzOptions => quartzOptions.WaitForJobsToComplete = true);

        return services;
    }
}
