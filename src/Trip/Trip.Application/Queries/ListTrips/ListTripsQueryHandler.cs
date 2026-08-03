using MediatR;
using Trip.Application.DTOs;
using Trip.Application.Interfaces;

namespace Trip.Application.Queries.ListTrips;

public sealed class ListTripsQueryHandler
    : IRequestHandler<ListTripsQuery, IReadOnlyList<TripDto>>
{
    private readonly ITripRepository _tripRepository;

    public ListTripsQueryHandler(ITripRepository tripRepository)
    {
        _tripRepository = tripRepository;
    }

    public async Task<IReadOnlyList<TripDto>> Handle(
        ListTripsQuery request,
        CancellationToken cancellationToken)
    {
        var trips = await _tripRepository.ListAsync(cancellationToken);

        return trips.Select(trip => new TripDto
        {
            TripId = trip.TripId,
            BusId = trip.BusId,
            RouteId = trip.RouteId,
            Status = trip.Status.ToString(),
            DepartureDate = trip.DepartureTime.Date,
            DepartureTime = trip.DepartureTime.Time,
            ArrivalDate = trip.ArrivalTime.Date,
            ArrivalTime = trip.ArrivalTime.Time,
            Origin = $"RouteId: {trip.RouteId}",
            Destination = $"BusId: {trip.BusId}",
            TotalSeats = trip.Seats.Count,
            AvailableSeats = trip.Seats.Count(s => s.IsAvailable),
            Price = trip.Price.Amount
        }).ToList();
    }
}
