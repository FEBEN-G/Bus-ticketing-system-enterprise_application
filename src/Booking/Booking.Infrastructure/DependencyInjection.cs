using Booking.Application;
using Booking.Application.Interfaces;
using Booking.Domain;
using Booking.Domain.Events;
using Booking.Infrastructure.Messaging;
using Booking.Infrastructure.Persistence;
using Booking.Infrastructure.Repositories;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Http;
using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "booking_db");

        services.AddDbContext<BookingDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BookingDbContext>());
        services.AddSingleton<IDateTimeProvider, Time.DateTimeProvider>();

        // Service-to-service HTTP clients: resilient (retry/timeout/circuit breaker)
        // and forwarding the caller's bearer token + correlation ID.
        services.AddHttpContextAccessor();
        services.AddTransient<AuthorizationForwardingHandler>();

        services.AddHttpClient<ITripService, ExternalServices.TripService>(client =>
            {
                client.BaseAddress = HttpServiceAddress.Require(configuration, "ExternalServices:TripApiUrl");
            })
            .AddHttpMessageHandler<AuthorizationForwardingHandler>()
            .AddStandardResilienceHandler();

        services.AddHttpClient<IPassengerService, ExternalServices.PassengerService>(client =>
            {
                client.BaseAddress = HttpServiceAddress.Require(configuration, "ExternalServices:PassengerApiUrl");
            })
            .AddHttpMessageHandler<AuthorizationForwardingHandler>()
            .AddStandardResilienceHandler();

        // Messaging: shared RabbitMQ connection, inbox-based idempotency and the
        // transactional outbox processor publishing this service's integration events.
        services.AddRabbitMqMessaging<BookingDbContext>(configuration);

        services.AddOutboxProcessing<BookingDbContext>(outbox =>
        {
            outbox.ExchangeName = MessagingConventions.Exchanges.Booking;
            outbox.MapEvent<BookingConfirmedForPaymentEvent>(MessagingConventions.RoutingKeys.BookingConfirmed);
            outbox.MapEvent<BookingConfirmedForNotificationEvent>(MessagingConventions.RoutingKeys.BookingConfirmedNotification);
            outbox.MapEvent<BookingCancelledDomainEvent>(MessagingConventions.RoutingKeys.BookingCancelled);
            outbox.MapEvent<BookingFailedDomainEvent>(MessagingConventions.RoutingKeys.BookingFailed);
            outbox.MapEvent<BookingCompletedEvent>(MessagingConventions.RoutingKeys.BookingCompleted);
        });

        services.AddHostedService<PaymentCompletedConsumer>();

        return services;
    }
}
