using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace BuildingBlocks.Infrastructure.Outbox;

public static class DbContextOutboxExtensions
{
    private static readonly JsonSerializerSettings SerializerSettings = new()
    {
        TypeNameHandling = TypeNameHandling.All
    };

    /// <summary>
    /// Converts all pending domain events on tracked entities into outbox messages.
    /// Call from <c>SaveChangesAsync</c> so events are stored atomically with state changes.
    /// </summary>
    public static void AddDomainEventsToOutbox(this DbContext context)
    {
        var domainEvents = context.ChangeTracker
            .Entries()
            .Select(entry => entry.Entity)
            .OfType<IHasDomainEvents>()
            .SelectMany(entity =>
            {
                var events = entity.GetDomainEvents();
                entity.ClearDomainEvents();
                return events;
            })
            .ToList();

        if (domainEvents.Count == 0)
        {
            return;
        }

        var outboxMessages = domainEvents
            .Select(domainEvent => new OutboxMessage(
                Guid.NewGuid(),
                domainEvent.OccurredOn == default ? DateTime.UtcNow : domainEvent.OccurredOn.ToUniversalTime(),
                domainEvent.GetType().Name,
                JsonConvert.SerializeObject(domainEvent, SerializerSettings)))
            .ToList();

        context.Set<OutboxMessage>().AddRange(outboxMessages);
    }
}
