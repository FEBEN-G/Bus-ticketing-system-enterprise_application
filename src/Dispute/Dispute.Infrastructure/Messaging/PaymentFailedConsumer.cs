using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Dispute.Infrastructure.Messaging;

/// <summary>
/// Observes payment failures that may lead to passenger disputes.
/// </summary>
internal sealed class PaymentFailedConsumer : RabbitMqConsumerService
{
    public PaymentFailedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<PaymentFailedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.Payment,
            Queue = "dispute.payment-failed",
            RoutingKeys = [MessagingConventions.RoutingKeys.PaymentFailed]
        }, logger)
    {
    }

    protected override Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var logger = scopedServices.GetRequiredService<ILogger<PaymentFailedConsumer>>();

        var message = JsonConvert.DeserializeObject<PaymentFailedMessage>(messageJson);
        if (message is null || message.BookingId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed payment.failed message payload.");
        }

        logger.LogInformation(
            "Received payment failure for booking {BookingId} (payment {PaymentId})",
            message.BookingId,
            message.PaymentId);

        return Task.CompletedTask;
    }

    private sealed record PaymentFailedMessage(Guid PaymentId, Guid BookingId, string? Reason);
}
