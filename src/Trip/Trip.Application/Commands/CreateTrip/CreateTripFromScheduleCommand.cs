using MediatR;

namespace Trip.Application.Commands.CreateTrip;

/// <summary>
/// Creates a bookable trip from a BusProvider <c>TripPublished</c> schedule event.
/// </summary>
public sealed record CreateTripFromScheduleCommand(
    Guid TripId,
    Guid BusId,
    Guid RouteId,
    DateOnly DepartureDate,
    TimeOnly DepartureTime,
    DateOnly ArrivalDate,
    TimeOnly ArrivalTime,
    int SeatCapacity,
    decimal Price
) : IRequest<Unit>;
