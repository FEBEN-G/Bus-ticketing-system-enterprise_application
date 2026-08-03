using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Notification.Domain;
using Notification.Domain.Entities;

namespace Notification.Infrastructure.Messaging;

internal sealed class PaymentCompletedConsumer : RabbitMqConsumerService
{
    public PaymentCompletedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<PaymentCompletedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Payment,
            Queue = "notification.payment-completed",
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

        var repository = scopedServices.GetRequiredService<INotificationRepository>();
        await repository.AddAsync(new NotificationEntity
        {
            Id = Guid.NewGuid(),
            UserId = message.BookingId,
            Message = message.Amount > 0
                ? $"Payment of {message.Amount} {message.Currency ?? "ETB"} completed successfully."
                : $"Payment completed for booking {message.BookingId}.",
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        });
    }

    private sealed record PaymentCompletedMessage(
        Guid BookingId,
        decimal Amount = 0,
        string? Currency = null);
}
