using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.Messaging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quartz;

namespace BuildingBlocks.Infrastructure.Outbox;

/// <summary>
/// Polls the outbox table and publishes pending domain events, both in-process
/// (MediatR) and to RabbitMQ for events mapped to a routing key. Failures are
/// retried up to <see cref="OutboxOptions{TDbContext}.MaxRetryCount"/> times,
/// after which the message is parked with its error recorded.
/// </summary>
[DisallowConcurrentExecution]
public sealed class ProcessOutboxMessagesJob<TDbContext> : IJob where TDbContext : DbContext
{
    private static readonly JsonSerializerSettings SerializerSettings = new()
    {
        TypeNameHandling = TypeNameHandling.All
    };

    private readonly TDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly IEventBus _eventBus;
    private readonly OutboxOptions<TDbContext> _options;
    private readonly ILogger<ProcessOutboxMessagesJob<TDbContext>> _logger;

    public ProcessOutboxMessagesJob(
        TDbContext dbContext,
        IPublisher publisher,
        IEventBus eventBus,
        IOptions<OutboxOptions<TDbContext>> options,
        ILogger<ProcessOutboxMessagesJob<TDbContext>> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _eventBus = eventBus;
        _options = options.Value;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var messages = await _dbContext
            .Set<OutboxMessage>()
            .Where(m => m.ProcessedOnUtc == null && m.RetryCount < _options.MaxRetryCount)
            .OrderBy(m => m.OccurredOnUtc)
            .Take(_options.BatchSize)
            .ToListAsync(context.CancellationToken);

        foreach (var message in messages)
        {
            try
            {
                var domainEvent = JsonConvert.DeserializeObject<IDomainEvent>(message.Content, SerializerSettings);
                if (domainEvent is null)
                {
                    message.Error = "Could not deserialize outbox message content.";
                    message.RetryCount = _options.MaxRetryCount;
                    continue;
                }

                if (_options.PublishToMediatR)
                {
                    await _publisher.Publish(domainEvent, context.CancellationToken);
                }

                if (_options.ExchangeName is not null &&
                    _options.RoutingKeys.TryGetValue(message.Type, out var routingKey))
                {
                    await _eventBus.PublishAsync(
                        _options.ExchangeName,
                        routingKey,
                        JsonConvert.SerializeObject(domainEvent),
                        message.Id.ToString(),
                        message.Type,
                        context.CancellationToken);
                }

                message.ProcessedOnUtc = DateTime.UtcNow;
                message.Error = null;
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Error = ex.ToString();
                _logger.LogError(
                    ex,
                    "Failed to process outbox message {MessageId} ({EventType}), attempt {Attempt}/{Max}",
                    message.Id,
                    message.Type,
                    message.RetryCount,
                    _options.MaxRetryCount);
            }
        }

        await _dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
