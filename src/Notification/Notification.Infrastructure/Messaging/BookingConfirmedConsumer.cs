using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Notification.Domain;
using Notification.Domain.Entities;

namespace Notification.Infrastructure.Messaging;

internal sealed class BookingConfirmedConsumer : RabbitMqConsumerService
{
    public BookingConfirmedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<BookingConfirmedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Booking,
            Queue = "notification.booking-confirmed",
            RoutingKeys = [MessagingConventions.RoutingKeys.BookingConfirmedNotification]
        }, logger)
    {
    }

    protected override async Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var message = JsonConvert.DeserializeObject<BookingConfirmedMessage>(messageJson);
        if (message is null || message.BookingId == Guid.Empty || message.PassengerId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed booking.confirmed.notification message payload.");
        }

        var repository = scopedServices.GetRequiredService<INotificationRepository>();
        await repository.AddAsync(new NotificationEntity
        {
            Id = Guid.NewGuid(),
            UserId = message.PassengerId,
            Message = $"Your booking {message.BookingId} has been confirmed.",
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        });
    }

    private sealed record BookingConfirmedMessage(Guid BookingId, Guid PassengerId);
}
