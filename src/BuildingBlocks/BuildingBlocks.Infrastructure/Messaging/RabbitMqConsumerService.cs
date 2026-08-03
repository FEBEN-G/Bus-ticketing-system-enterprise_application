using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Infrastructure.Inbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BuildingBlocks.Infrastructure.Messaging;

/// <summary>
/// Base class for RabbitMQ consumers. Provides:
/// - durable, consumer-owned queues bound to the publisher's exchange,
/// - a dead-letter queue (<c>{queue}.dlq</c>) for messages that fail repeatedly,
/// - manual acknowledgements with one broker-level redelivery before dead-lettering,
/// - idempotent handling through the inbox store (safe for at-least-once delivery).
/// </summary>
public abstract class RabbitMqConsumerService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IRabbitMqConnectionAccessor _connectionAccessor;
    private readonly RabbitMqConsumerOptions _options;
    private readonly ILogger _logger;

    protected RabbitMqConsumerService(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        RabbitMqConsumerOptions options,
        ILogger logger)
    {
        _serviceProvider = serviceProvider;
        _connectionAccessor = connectionAccessor;
        _options = options;
        _logger = logger;
    }

    protected virtual string ConsumerName => GetType().Name;

    /// <summary>Handles a single message. Resolve scoped services from <paramref name="scopedServices"/>.</summary>
    protected abstract Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "{Consumer}: broker unavailable or channel faulted, retrying in 5s",
                    ConsumerName);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(CancellationToken stoppingToken)
    {
        var connection = await _connectionAccessor.GetConnectionAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        var dlxExchange = $"{_options.Queue}.dlx";
        var dlq = $"{_options.Queue}.dlq";

        await channel.ExchangeDeclareAsync(_options.Exchange, ExchangeType.Direct, durable: true,
            autoDelete: false, arguments: null, cancellationToken: stoppingToken);

        await channel.ExchangeDeclareAsync(dlxExchange, ExchangeType.Fanout, durable: true,
            autoDelete: false, arguments: null, cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(dlq, durable: true, exclusive: false, autoDelete: false,
            arguments: null, cancellationToken: stoppingToken);

        await channel.QueueBindAsync(dlq, dlxExchange, routingKey: string.Empty,
            arguments: null, cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            _options.Queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = dlxExchange
            },
            cancellationToken: stoppingToken);

        foreach (var routingKey in _options.RoutingKeys)
        {
            await channel.QueueBindAsync(_options.Queue, _options.Exchange, routingKey,
                arguments: null, cancellationToken: stoppingToken);
        }

        await channel.BasicQosAsync(0, _options.PrefetchCount, global: false, cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = ea.Body.ToArray();
            var messageId = ea.BasicProperties.MessageId ?? ComputeFallbackMessageId(body);
            var eventType = ea.BasicProperties.Type ?? ea.RoutingKey;

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var inbox = scope.ServiceProvider.GetRequiredService<IInboxStore>();

                if (await inbox.HasProcessedAsync(messageId, ConsumerName, stoppingToken))
                {
                    _logger.LogInformation(
                        "{Consumer}: skipping duplicate message {MessageId} ({EventType})",
                        ConsumerName, messageId, eventType);
                    await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
                    return;
                }

                await HandleMessageAsync(Encoding.UTF8.GetString(body), scope.ServiceProvider, stoppingToken);
                await inbox.MarkProcessedAsync(messageId, ConsumerName, stoppingToken);

                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
                _logger.LogInformation(
                    "{Consumer}: processed message {MessageId} ({EventType})",
                    ConsumerName, messageId, eventType);
            }
            catch (Exception ex)
            {
                // First failure: requeue once. Second failure (redelivered): dead-letter.
                var requeue = !ea.Redelivered;
                _logger.LogError(
                    ex,
                    "{Consumer}: failed to process message {MessageId} ({EventType}); {Action}",
                    ConsumerName, messageId, eventType, requeue ? "requeueing" : "dead-lettering");

                await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: requeue,
                    cancellationToken: stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(_options.Queue, autoAck: false, consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "{Consumer} listening on queue {Queue} (exchange {Exchange}, routing keys: {RoutingKeys})",
            ConsumerName, _options.Queue, _options.Exchange, string.Join(", ", _options.RoutingKeys));

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private static string ComputeFallbackMessageId(byte[] body)
    {
        var hash = SHA256.HashData(body);
        return Convert.ToHexString(hash);
    }
}
