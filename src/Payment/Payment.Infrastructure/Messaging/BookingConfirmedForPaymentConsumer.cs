using BuildingBlocks.Infrastructure.Messaging;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Payment.Application.Commands.CreatePayment;

namespace Payment.Infrastructure.Messaging;

/// <summary>
/// Creates a pending payment once Booking confirms a reservation for payment.
/// </summary>
internal sealed class BookingConfirmedConsumer : RabbitMqConsumerService
{
    public BookingConfirmedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<BookingConfirmedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Booking,
            Queue = "payment.booking-confirmed",
            RoutingKeys = [MessagingConventions.RoutingKeys.BookingConfirmed]
        }, logger)
    {
    }

    protected override async Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var message = JsonConvert.DeserializeObject<BookingConfirmedMessage>(messageJson);
        if (message is null || message.BookingId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed booking.confirmed message payload.");
        }

        var sender = scopedServices.GetRequiredService<ISender>();
        await sender.Send(
            new CreatePaymentCommand(message.BookingId, message.TotalAmount, "USD"),
            cancellationToken);
    }

    private sealed record BookingConfirmedMessage(Guid BookingId, decimal TotalAmount);
}
