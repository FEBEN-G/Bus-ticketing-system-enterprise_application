using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure.Outbox;

/// <summary>
/// Per-service outbox processing options. The generic parameter ties the options
/// instance to the service's DbContext so multiple contexts could coexist.
/// </summary>
public sealed class OutboxOptions<TDbContext> where TDbContext : DbContext
{
    /// <summary>RabbitMQ exchange the service publishes its integration events to.</summary>
    public string? ExchangeName { get; set; }

    /// <summary>
    /// Maps a CLR event type name (e.g. <c>BookingConfirmedForPaymentEvent</c>) to a routing key
    /// (e.g. <c>booking.confirmed</c>). Events without a mapping are only dispatched in-process.
    /// </summary>
    public Dictionary<string, string> RoutingKeys { get; } = new();

    public int BatchSize { get; set; } = 20;

    /// <summary>Messages failing more than this many times are parked (dead-letter outbox).</summary>
    public int MaxRetryCount { get; set; } = 5;

    public int PollingIntervalSeconds { get; set; } = 10;

    /// <summary>Re-dispatch events in-process through MediatR (for local side effects).</summary>
    public bool PublishToMediatR { get; set; } = true;

    public OutboxOptions<TDbContext> MapEvent<TEvent>(string routingKey)
    {
        RoutingKeys[typeof(TEvent).Name] = routingKey;
        return this;
    }
}
