using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notification.Domain;
using Notification.Infrastructure.Messaging;
using Notification.Infrastructure.Persistence;

namespace Notification.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgresConnectionString.Resolve(configuration, "notification_db");

        services.AddDbContext<NotificationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddRabbitMqMessaging<NotificationDbContext>(configuration);

        services.AddHostedService<PaymentCompletedConsumer>();
        services.AddHostedService<BookingConfirmedConsumer>();
        services.AddHostedService<TripScheduleUpdatedConsumer>();

        return services;
    }
}
