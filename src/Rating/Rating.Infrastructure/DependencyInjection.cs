using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rating.Application.Interfaces;
using Rating.Infrastructure.Messaging;
using Rating.Infrastructure.Persistence;
using Rating.Infrastructure.Repositories;

namespace Rating.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "rating_db");

        services.AddDbContext<RatingDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IRatingRepository, RatingRepository>();

        services.AddRabbitMqMessaging<RatingDbContext>(configuration);

        // Rating currently emits few/no integration events; outbox is still wired for future use.
        services.AddOutboxProcessing<RatingDbContext>(outbox =>
        {
            outbox.ExchangeName = MessagingConventions.Exchanges.Rating;
        });

        services.AddHostedService<TripCompletedConsumer>();

        return services;
    }
}
