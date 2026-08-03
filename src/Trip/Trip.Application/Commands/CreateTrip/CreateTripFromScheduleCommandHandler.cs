using MediatR;
using Trip.Application.Interfaces;
using Trip.Domain.ValueObjects;
using TripAggregates = Trip.Domain.Aggregates.Trip;

namespace Trip.Application.Commands.CreateTrip;

public sealed class CreateTripFromScheduleCommandHandler
    : IRequestHandler<CreateTripFromScheduleCommand, Unit>
{
    private readonly ITripRepository _tripRepository;

    public CreateTripFromScheduleCommandHandler(ITripRepository tripRepository)
    {
        _tripRepository = tripRepository;
    }

    public async Task<Unit> Handle(
        CreateTripFromScheduleCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _tripRepository.GetByIdAsync(request.TripId, cancellationToken);
        if (existing is not null)
        {
            return Unit.Value;
        }

        if (request.SeatCapacity < 1)
        {
            throw new InvalidOperationException("Seat capacity must be at least 1.");
        }

        var trip = new TripAggregates(
            request.TripId,
            new TravelDateTime(request.DepartureDate, request.DepartureTime),
            new TravelDateTime(request.ArrivalDate, request.ArrivalTime),
            request.BusId,
            request.RouteId,
            request.SeatCapacity,
            new TripPrice(request.Price));

        await _tripRepository.AddAsync(trip, cancellationToken);
        return Unit.Value;
    }
}
