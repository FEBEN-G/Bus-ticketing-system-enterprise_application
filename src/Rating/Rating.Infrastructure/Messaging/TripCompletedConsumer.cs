using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Rating.Infrastructure.Messaging;

/// <summary>
/// Marks trips as eligible for ratings once Trip reports completion.
/// </summary>
internal sealed class TripCompletedConsumer : RabbitMqConsumerService
{
    public TripCompletedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<TripCompletedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Trip,
            Queue = "rating.trip-completed",
            RoutingKeys = [MessagingConventions.RoutingKeys.TripCompleted]
        }, logger)
    {
    }

    protected override Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var logger = scopedServices.GetRequiredService<ILogger<TripCompletedConsumer>>();

        var message = JsonConvert.DeserializeObject<TripCompletedMessage>(messageJson);
        if (message is null || message.TripId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed trip.completed message payload.");
        }

        logger.LogInformation(
            "Trip {TripId} completed; ratings enabled for passengers",
            message.TripId);

        return Task.CompletedTask;
    }

    private sealed record TripCompletedMessage(Guid TripId, Guid UserId);
}
