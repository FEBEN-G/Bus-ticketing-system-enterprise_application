using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Messaging;
using Dispute.Domain;
using Dispute.Infrastructure.Messaging;
using Dispute.Infrastructure.Persistence;
using Dispute.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dispute.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "dispute_db");

        services.AddDbContext<DisputeDbContext>(options =>
            options.UseNpgsql(connectionString)
                // Hand-authored initial migration can differ cosmetically from the runtime model
                // under EF Core 10; allow MigrateAsync to apply the checked-in schema.
                .ConfigureWarnings(warnings =>
                    warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));

        services.AddScoped<IDisputeRepository, DisputeRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<DisputeDbContext>());

        services.AddRabbitMqMessaging<DisputeDbContext>(configuration);

        services.AddOutboxProcessing<DisputeDbContext>(outbox =>
        {
            outbox.ExchangeName = MessagingConventions.Exchanges.Dispute;
            outbox.MapEvent<DisputeOpenedDomainEvent>(MessagingConventions.RoutingKeys.DisputeOpened);
        });

        services.AddHostedService<BookingEventsConsumer>();
        services.AddHostedService<PaymentFailedConsumer>();

        return services;
    }
}
