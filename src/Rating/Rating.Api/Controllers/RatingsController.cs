using BuildingBlocks.Web.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rating.Application.Commands.CreateRating;
using Rating.Application.Queries.GetRatingsByTrip;
using Rating.Application.Queries.GetRatingsByUser;
using Rating.Application.DTOs;

namespace Rating.Api.Controllers;

[ApiController]
[Route("ratings")]
public sealed class RatingsController : ControllerBase
{
    private readonly ISender _sender;

    public RatingsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.PassengerAccess)]
    public async Task<IActionResult> CreateRating([FromBody] CreateRatingRequest request)
    {
        var command = new CreateRatingCommand(
            request.TripId,
            request.UserId,
            request.TargetId,
            request.Stars,
            request.Comment
        );

        var ratingId = await _sender.Send(command);
        return CreatedAtAction(
            nameof(GetRatingsByTrip),
            new { tripId = request.TripId },
            new { id = ratingId }
        );
    }

    [HttpGet("{tripId:guid}")]
    [Authorize(Policy = AuthorizationPolicies.AuthenticatedAccess)]
    public async Task<IActionResult> GetRatingsByTrip(Guid tripId)
    {
        var result = await _sender.Send(new GetRatingsByTripQuery(tripId));
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}")]
    [Authorize(Policy = AuthorizationPolicies.PassengerAccess)]
    public async Task<IActionResult> GetRatingsByUser(Guid userId)
    {
        var result = await _sender.Send(new GetRatingsByUserQuery(userId));
        return Ok(result);
    }
}
