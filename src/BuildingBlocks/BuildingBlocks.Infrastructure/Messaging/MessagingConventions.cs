namespace BuildingBlocks.Infrastructure.Messaging;

/// <summary>
/// System-wide messaging conventions. Every service publishes to its own direct
/// exchange; every consumer owns a private queue named <c>{service}.{event}</c>
/// bound with the event's routing key, so consumers never compete across services.
/// </summary>
public static class MessagingConventions
{
    public static class Exchanges
    {
        public const string Booking = "booking.exchange";
        public const string Payment = "payment.exchange";
        public const string Trip = "trip.exchange";
        public const string Passenger = "passenger.exchange";
        public const string Dispute = "dispute.exchange";
        public const string BusProvider = "busprovider.exchange";
        public const string Rating = "rating.exchange";
    }

    public static class RoutingKeys
    {
        // Booking events
        public const string BookingConfirmed = "booking.confirmed";
        public const string BookingConfirmedNotification = "booking.confirmed.notification";
        public const string BookingCancelled = "booking.cancelled";
        public const string BookingFailed = "booking.failed";
        public const string BookingCompleted = "booking.completed";

        // Payment events
        public const string PaymentCompleted = "payment.completed";
        public const string PaymentFailed = "payment.failed";

        // Trip events
        public const string TripScheduleUpdated = "trip.schedule-updated";
        public const string TripCompleted = "trip.completed";
        public const string TripCancelled = "trip.cancelled";
        public const string TripSeatReserved = "trip.seat-reserved";
        public const string TripSeatReleased = "trip.seat-released";

        // Passenger events
        public const string PassengerRegistered = "passenger.registered";

        // Dispute events
        public const string DisputeOpened = "dispute.opened";
        public const string DisputeResolved = "dispute.resolved";

        // BusProvider events
        public const string BusProviderRegistered = "busprovider.registered";
        public const string BusAdded = "busprovider.bus-added";
        public const string RouteCreated = "busprovider.route-created";
        public const string TripPublished = "busprovider.trip-published";
    }
}
