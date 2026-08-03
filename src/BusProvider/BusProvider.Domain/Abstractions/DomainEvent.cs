using BuildingBlocks.Domain;

namespace BusProvider.Domain.Abstractions;

public abstract record DomainEvent(Guid Id, DateTime OccurredOnUtc) : IDomainEvent
{
    public DateTime OccurredOn => OccurredOnUtc;
}
