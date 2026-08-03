using System.Text;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace BuildingBlocks.Infrastructure.Messaging;

public sealed class RabbitMqEventBus : IEventBus
{
    private readonly IRabbitMqConnectionAccessor _connectionAccessor;
    private readonly ILogger<RabbitMqEventBus> _logger;

    public RabbitMqEventBus(IRabbitMqConnectionAccessor connectionAccessor, ILogger<RabbitMqEventBus> logger)
    {
        _connectionAccessor = connectionAccessor;
        _logger = logger;
    }

    public async Task PublishAsync(
        string exchange,
        string routingKey,
        string payloadJson,
        string messageId,
        string eventType,
        CancellationToken cancellationToken = default)
    {
        var connection = await _connectionAccessor.GetConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            exchange: exchange,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        var properties = new BasicProperties
        {
            MessageId = messageId,
            Type = eventType,
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent
        };

        await channel.BasicPublishAsync(
            exchange: exchange,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: properties,
            body: Encoding.UTF8.GetBytes(payloadJson),
            cancellationToken: cancellationToken);

        _logger.LogInformation(
            "Published integration event {EventType} ({MessageId}) to {Exchange}/{RoutingKey}",
            eventType, messageId, exchange, routingKey);
    }
}
