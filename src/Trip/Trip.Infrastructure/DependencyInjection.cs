using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Http;
using BuildingBlocks.Infrastructure.Messaging;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Trip.Application.Interfaces;
using Trip.Domain.Events;
using Trip.Infrastructure.Clients;
using Trip.Infrastructure.Messaging;
using Trip.Infrastructure.Persistence;
using Trip.Infrastructure.Repositories;

namespace Trip.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "trip_db");

        services.AddDbContext<TripDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ITripRepository, TripRepository>();

        services.AddHttpContextAccessor();
        services.AddTransient<AuthorizationForwardingHandler>();

        services.AddHttpClient<IBusProviderGateway, BusProviderClient>(client =>
            {
                client.BaseAddress = HttpServiceAddress.Require(configuration, "ExternalServices:BusProviderApiUrl");
            })
            .AddHttpMessageHandler<AuthorizationForwardingHandler>()
            .AddStandardResilienceHandler();

        services.AddRabbitMqMessaging<TripDbContext>(configuration);

        services.AddOutboxProcessing<TripDbContext>(outbox =>
        {
            outbox.ExchangeName = MessagingConventions.Exchanges.Trip;
            outbox.MapEvent<TripCompleted>(MessagingConventions.RoutingKeys.TripCompleted);
            outbox.MapEvent<TripCancelled>(MessagingConventions.RoutingKeys.TripCancelled);
            outbox.MapEvent<TripScheduleUpdated>(MessagingConventions.RoutingKeys.TripScheduleUpdated);
            outbox.MapEvent<TripSeatReserved>(MessagingConventions.RoutingKeys.TripSeatReserved);
            outbox.MapEvent<TripSeatReleased>(MessagingConventions.RoutingKeys.TripSeatReleased);
        });

        // Schedules created in BusProvider publish TripPublished; this makes them bookable.
        services.AddHostedService<TripPublishedConsumer>();

        return services;
    }
}
