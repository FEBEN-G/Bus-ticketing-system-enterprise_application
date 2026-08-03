using MediatR;
using Trip.Application.DTOs;

namespace Trip.Application.Queries.ListTrips;

public sealed record ListTripsQuery : IRequest<IReadOnlyList<TripDto>>;
