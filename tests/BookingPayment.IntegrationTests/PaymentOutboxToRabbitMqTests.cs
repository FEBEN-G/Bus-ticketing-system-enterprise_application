using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Messaging;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Payment.Domain.Entities;
using Payment.Domain.Events;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Persistence;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;

namespace BookingPayment.IntegrationTests;

/// <summary>
/// Validates the Payment outbox → RabbitMQ publish path that Booking consumes
/// on the booking.payment-completed queue (eventual consistency core of the booking flow).
/// </summary>
public sealed class PaymentOutboxToRabbitMqTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:15-alpine")
        .WithDatabase("payment_it")
        .WithUsername("admin")
        .WithPassword("admin")
        .Build();

    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder()
        .WithImage("rabbitmq:3-management-alpine")
        .Build();

    public async Task InitializeAsync()
    {
        await Task.WhenAll(_postgres.StartAsync(), _rabbitMq.StartAsync());
    }

    public async Task DisposeAsync()
    {
        await Task.WhenAll(_postgres.DisposeAsync().AsTask(), _rabbitMq.DisposeAsync().AsTask());
    }

    [Fact]
    public async Task Outbox_message_is_published_to_payment_completed_routing_key()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Database"] = _postgres.GetConnectionString(),
                ["RabbitMq:HostName"] = _rabbitMq.Hostname,
                ["RabbitMq:Port"] = _rabbitMq.GetMappedPublicPort(5672).ToString(),
                ["RabbitMq:UserName"] = "guest",
                ["RabbitMq:Password"] = "guest"
            })
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddDbContext<PaymentDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Database")));
        services.AddRabbitMqMessaging<PaymentDbContext>(configuration);
        services.AddLogging();

        await using var provider = services.BuildServiceProvider();

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
            await db.Database.MigrateAsync();
        }

        var bookingId = Guid.NewGuid();
        var payment = new PaymentEntity(bookingId, new Money(150, "ETB"), PaymentMethod.Card);
        payment.MarkAsSuccess();

        OutboxMessage? outboxRow;
        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
            db.Payments.Add(payment);
            await db.SaveChangesAsync();

            outboxRow = await db.Set<OutboxMessage>()
                .SingleOrDefaultAsync(m => m.Type.Contains(nameof(PaymentCompleted)));
        }

        Assert.NotNull(outboxRow);

        var eventBus = provider.GetRequiredService<IEventBus>();
        await eventBus.PublishAsync(
            MessagingConventions.Exchanges.Payment,
            MessagingConventions.RoutingKeys.PaymentCompleted,
            outboxRow!.Content,
            outboxRow.Id.ToString(),
            outboxRow.Type,
            CancellationToken.None);

        var received = await WaitForMessageAsync(
            _rabbitMq,
            MessagingConventions.Exchanges.Payment,
            "integration.payment-completed",
            MessagingConventions.RoutingKeys.PaymentCompleted,
            TimeSpan.FromSeconds(20));

        Assert.False(string.IsNullOrWhiteSpace(received));
        Assert.Contains(bookingId.ToString(), received, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<string?> WaitForMessageAsync(
        RabbitMqContainer rabbitMq,
        string exchange,
        string queue,
        string routingKey,
        TimeSpan timeout)
    {
        var factory = new ConnectionFactory
        {
            HostName = rabbitMq.Hostname,
            Port = rabbitMq.GetMappedPublicPort(5672),
            UserName = "guest",
            Password = "guest"
        };

        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(exchange, ExchangeType.Direct, durable: true);
        await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false);
        await channel.QueueBindAsync(queue, exchange, routingKey);

        var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            tcs.TrySetResult(Encoding.UTF8.GetString(ea.Body.ToArray()));
            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
        };

        await channel.BasicConsumeAsync(queue, autoAck: false, consumer);

        var completed = await Task.WhenAny(tcs.Task, Task.Delay(timeout));
        return completed == tcs.Task ? await tcs.Task : null;
    }
}
