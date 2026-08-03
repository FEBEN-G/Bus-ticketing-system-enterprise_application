using BuildingBlocks.Web.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trip.Application.Commands.CreateTrip;
using Trip.Application.Commands.UpdateTrip;
using Trip.Application.Commands.CancelTrip;
using Trip.Application.Queries.GetTripById;
using Trip.Application.Queries.GetTripSeats;
using Trip.Application.Queries.ListTrips;
using Trip.Application.Commands.CompleteTrip;
using Trip.Domain.ValueObjects;

namespace Trip.Api.Controllers;

[ApiController]
[Route("trips")]
public sealed class TripsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TripsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.AuthenticatedAccess)]
    public async Task<IActionResult> ListTrips()
    {
        var trips = await _mediator.Send(new ListTripsQuery());
        return Ok(trips);
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ProviderAccess)]
    public async Task<IActionResult> CreateTrip([FromBody] CreateTripRequest request)
    {
        var tripId = Guid.NewGuid();
        var command = new CreateTripCommand(
            tripId,
            request.BusId,
            request.RouteId,
            new TravelDateTime(request.DepartureDate, request.DepartureTime),
            new TravelDateTime(request.ArrivalDate, request.ArrivalTime),
            new TripPrice(request.Price)
        );

        await _mediator.Send(command);

        return CreatedAtAction(
            nameof(GetTripById),
            new { id = tripId },
            new { id = tripId }
        );
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.PassengerAccess)]
    public async Task<IActionResult> GetTripById(Guid id)
    {
        var result = await _mediator.Send(new GetTripByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ProviderAccess)]
    public async Task<IActionResult> UpdateTrip(Guid id, [FromBody] UpdateTripRequest request)
    {
        var command = new UpdateTripCommand(
            id,
            new TravelDateTime(request.NewDepartureDate, request.NewDepartureTime),
            new TravelDateTime(request.NewArrivalDate, request.NewArrivalTime),
            new TripPrice(request.NewPrice)
        );

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ProviderAccess)]
    public async Task<IActionResult> CancelTrip(Guid id)
    {
        await _mediator.Send(new CancelTripCommand(id));
        return NoContent();
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Policy = AuthorizationPolicies.ProviderAccess)]
    public async Task<IActionResult> CompleteTrip(Guid id)
    {
        await _mediator.Send(new CompleteTripCommand(id));
        return NoContent();
    }

    [HttpGet("{id:guid}/seats")]
    [Authorize(Policy = AuthorizationPolicies.PassengerAccess)]
    public async Task<IActionResult> GetTripSeats(Guid id)
    {
        var seats = await _mediator.Send(new GetTripSeatsQuery(id));
        return Ok(seats);
    }
}
