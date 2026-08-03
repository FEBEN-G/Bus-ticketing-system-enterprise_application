using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Notification.Infrastructure.Messaging;

internal sealed class TripScheduleUpdatedConsumer : RabbitMqConsumerService
{
    public TripScheduleUpdatedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<TripScheduleUpdatedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Trip,
            Queue = "notification.trip-schedule-updated",
            RoutingKeys = [MessagingConventions.RoutingKeys.TripScheduleUpdated]
        }, logger)
    {
    }

    protected override Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var message = JsonConvert.DeserializeObject<TripScheduleUpdatedMessage>(messageJson);
        if (message is null || message.TripId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed trip.schedule-updated message payload.");
        }

        // Persisting fan-out notifications for affected passengers requires Booking/Trip
        // lookups; acknowledge and validate the payload shape for now.
        return Task.CompletedTask;
    }

    private sealed record TripScheduleUpdatedMessage(Guid TripId);
}
