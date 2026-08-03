using BuildingBlocks.Domain;

namespace BusProvider.Domain.Abstractions;

/// <summary>
/// Aggregate root that collects domain events for the transactional outbox.
/// Inherits the local <see cref="Entity"/> (not BuildingBlocks.Domain.Entity) so Id remains settable.
/// </summary>
public abstract class AggregateRoot : Entity, IHasDomainEvents
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyList<IDomainEvent> GetDomainEvents() => _domainEvents.ToList();

    protected void RaiseDomainEvent(DomainEvent @event)
    {
        _domainEvents.Add(@event);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}
