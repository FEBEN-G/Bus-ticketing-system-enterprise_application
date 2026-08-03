namespace Booking.Domain.Events;

/// <summary>Integration event consumed by the Payment service to initiate payment.</summary>
public record BookingConfirmedForPaymentEvent(Guid BookingId, decimal TotalAmount)
    : BookingConfirmedDomainEvent(BookingId, TotalAmount);
