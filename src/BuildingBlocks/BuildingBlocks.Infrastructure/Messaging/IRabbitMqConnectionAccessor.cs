using RabbitMQ.Client;

namespace BuildingBlocks.Infrastructure.Messaging;

/// <summary>
/// Provides a lazily created, shared RabbitMQ connection for the whole process.
/// </summary>
public interface IRabbitMqConnectionAccessor
{
    Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken = default);
}
