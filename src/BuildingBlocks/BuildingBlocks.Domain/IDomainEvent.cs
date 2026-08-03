using MediatR;

namespace BuildingBlocks.Domain;

/// <summary>
/// Marker interface for domain events. Extends <see cref="INotification"/> so events
/// can be re-dispatched in-process through MediatR by the outbox processor.
/// </summary>
public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}
