using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Passenger.Application.Abstractions;
using Passenger.Domain.Events;
using Passenger.Domain.Repositories;
using Passenger.Infrastructure.Persistence.DbContext;
using Passenger.Infrastructure.Repositories;
using Passenger.Infrastructure.Time;

namespace Passenger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "passenger_db");

        services.AddDbContext<PassengerDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IPassengerRepository, PassengerRepository>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        services.AddRabbitMqMessaging<PassengerDbContext>(configuration);

        services.AddOutboxProcessing<PassengerDbContext>(outbox =>
        {
            outbox.ExchangeName = MessagingConventions.Exchanges.Passenger;
            outbox.MapEvent<PassengerRegistered>(MessagingConventions.RoutingKeys.PassengerRegistered);
        });

        return services;
    }
}
