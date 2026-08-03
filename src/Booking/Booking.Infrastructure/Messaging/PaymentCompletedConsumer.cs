using Booking.Application;
using BuildingBlocks.Infrastructure.Messaging;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Booking.Infrastructure.Messaging;

/// <summary>
/// Completes the booking once the Payment service reports a successful payment.
/// </summary>
internal sealed class PaymentCompletedConsumer : RabbitMqConsumerService
{
    public PaymentCompletedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<PaymentCompletedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Payment,
            Queue = "booking.payment-completed",
            RoutingKeys = [MessagingConventions.RoutingKeys.PaymentCompleted]
        }, logger)
    {
    }

    protected override async Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var message = JsonConvert.DeserializeObject<PaymentCompletedMessage>(messageJson);
        if (message is null || message.BookingId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed payment.completed message payload.");
        }

        var sender = scopedServices.GetRequiredService<ISender>();
        await sender.Send(new CompleteBookingCommand(message.BookingId), cancellationToken);
    }

    private sealed record PaymentCompletedMessage(Guid BookingId);
}
