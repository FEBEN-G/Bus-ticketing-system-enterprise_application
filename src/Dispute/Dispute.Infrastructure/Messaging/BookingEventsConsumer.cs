using BuildingBlocks.Infrastructure.Messaging;
using Dispute.Application;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace Dispute.Infrastructure.Messaging;

/// <summary>
/// Reacts to booking lifecycle failures/cancellations by preparing or opening disputes.
/// </summary>
internal sealed class BookingEventsConsumer : RabbitMqConsumerService
{
    public BookingEventsConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<BookingEventsConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Booking,
            Queue = "dispute.booking-events",
            RoutingKeys =
            [
                MessagingConventions.RoutingKeys.BookingCancelled,
                MessagingConventions.RoutingKeys.BookingFailed
            ]
        }, logger)
    {
    }

    protected override async Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var logger = scopedServices.GetRequiredService<ILogger<BookingEventsConsumer>>();
        var payload = JObject.Parse(messageJson);

        if (payload.TryGetValue("PassengerId", StringComparison.OrdinalIgnoreCase, out var passengerToken)
            && passengerToken.Type != JTokenType.Null
            && Guid.TryParse(passengerToken.ToString(), out var passengerId)
            && passengerId != Guid.Empty)
        {
            var failed = payload.ToObject<BookingFailedMessage>()
                ?? throw new InvalidOperationException("Malformed booking.failed message payload.");

            if (failed.BookingId == Guid.Empty)
            {
                throw new InvalidOperationException("Malformed booking.failed message payload.");
            }

            var sender = scopedServices.GetRequiredService<ISender>();
            await sender.Send(new OpenDisputeCommand(
                failed.BookingId,
                failed.PassengerId,
                "AUTO_FAIL",
                "Automatic dispute for failed booking.",
                "System: Booking failed. Opening dispute for investigation."), cancellationToken);

            logger.LogInformation(
                "Automatically opened dispute for failed booking {BookingId}",
                failed.BookingId);
            return;
        }

        var cancelled = payload.ToObject<BookingCancelledMessage>();
        if (cancelled is null || cancelled.BookingId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed booking event payload for dispute consumer.");
        }

        logger.LogInformation(
            "Received booking cancellation for {BookingId}; no automatic dispute opened",
            cancelled.BookingId);
    }

    private sealed record BookingFailedMessage(Guid BookingId, Guid PassengerId);

    private sealed record BookingCancelledMessage(Guid BookingId);
}
