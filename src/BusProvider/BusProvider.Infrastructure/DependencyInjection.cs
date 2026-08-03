using BusProvider.Domain.Events;
using BusProvider.Domain.Interfaces;
using BusProvider.Infrastructure.Persistence;
using BusProvider.Infrastructure.Repositories;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusProvider.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "busprovider_db");

        services.AddDbContext<BusProviderDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IBusProviderRepository, BusProviderRepository>();
        services.AddScoped<IBusRepository, BusRepository>();
        services.AddScoped<IRouteRepository, RouteRepository>();
        services.AddScoped<IScheduleRepository, ScheduleRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddRabbitMqMessaging<BusProviderDbContext>(configuration);

        services.AddOutboxProcessing<BusProviderDbContext>(outbox =>
        {
            outbox.ExchangeName = MessagingConventions.Exchanges.BusProvider;
            outbox.MapEvent<BusProviderRegistered>(MessagingConventions.RoutingKeys.BusProviderRegistered);
            outbox.MapEvent<BusAdded>(MessagingConventions.RoutingKeys.BusAdded);
            outbox.MapEvent<RouteCreated>(MessagingConventions.RoutingKeys.RouteCreated);
            outbox.MapEvent<TripPublished>(MessagingConventions.RoutingKeys.TripPublished);
        });

        return services;
    }
}
