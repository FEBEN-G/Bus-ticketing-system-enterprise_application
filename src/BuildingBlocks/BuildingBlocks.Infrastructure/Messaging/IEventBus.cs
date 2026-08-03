namespace BuildingBlocks.Infrastructure.Messaging;

/// <summary>
/// Publishes integration events to the message broker.
/// </summary>
public interface IEventBus
{
    Task PublishAsync(
        string exchange,
        string routingKey,
        string payloadJson,
        string messageId,
        string eventType,
        CancellationToken cancellationToken = default);
}
