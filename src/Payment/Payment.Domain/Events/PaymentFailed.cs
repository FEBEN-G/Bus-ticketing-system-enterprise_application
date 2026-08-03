namespace Payment.Domain.Events;

public sealed record PaymentFailed(Guid PaymentId, Guid BookingId, string Reason) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
