using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Messaging;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Abstractions;
using Payment.Domain.Events;
using Payment.Domain.Repositories;
using Payment.Infrastructure.Messaging;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Repositories;
using Payment.Infrastructure.Storage;

namespace Payment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "payment_db");

        services.AddDbContext<PaymentDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddSingleton<IReceiptStorage, LocalReceiptStorage>();

        services.AddRabbitMqMessaging<PaymentDbContext>(configuration);

        services.AddOutboxProcessing<PaymentDbContext>(outbox =>
        {
            outbox.ExchangeName = MessagingConventions.Exchanges.Payment;
            outbox.MapEvent<PaymentCompleted>(MessagingConventions.RoutingKeys.PaymentCompleted);
            outbox.MapEvent<PaymentFailed>(MessagingConventions.RoutingKeys.PaymentFailed);
        });

        services.AddHostedService<BookingConfirmedConsumer>();

        return services;
    }
}
