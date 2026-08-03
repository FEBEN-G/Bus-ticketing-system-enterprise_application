namespace BuildingBlocks.Domain;

/// <summary>
/// Implemented by aggregates that raise domain events. The owning DbContext collects
/// and clears these events on save, persisting them to the transactional outbox.
/// Prefer inheriting <see cref="Entity"/>; implement this directly only when the
/// aggregate cannot use the shared base class.
/// </summary>
public interface IHasDomainEvents
{
    IReadOnlyList<IDomainEvent> GetDomainEvents();

    void ClearDomainEvents();
}
