namespace BuildingBlocks.Infrastructure.Messaging;

public sealed class RabbitMqConsumerOptions
{
    /// <summary>Exchange the queue binds to (declared as durable direct exchange).</summary>
    public required string Exchange { get; init; }

    /// <summary>
    /// Consumer-owned queue. Convention: <c>{service}.{event}</c> (e.g. <c>notification.payment-completed</c>)
    /// so multiple services consuming the same event never compete for messages.
    /// </summary>
    public required string Queue { get; init; }

    public required IReadOnlyList<string> RoutingKeys { get; init; }

    public ushort PrefetchCount { get; init; } = 10;
}
