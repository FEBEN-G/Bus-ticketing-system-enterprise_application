using BuildingBlocks.Web.Auth;
using MediatR;
using Passenger.Api.AuthAndMiddleware;
using Passenger.Application.Commands.DeletePassenger;
using Passenger.Application.Commands.RegisterPassenger;
using Passenger.Application.Commands.UpdatePassenger;
using Passenger.Application.Queries.GetPassengerById;
using Passenger.Domain.Entities;

namespace Passenger.Api.Endpoints;

public static class PassengerEndpoints
{
    public static IEndpointRouteBuilder MapPassengerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/passengers")
            .WithTags("Passengers");

        // PassengerId is the Keycloak user `sub` so bookings stay tied to the JWT.
        group.MapPost("/", RegisterPassenger)
             .RequireAuthorization(AuthorizationPolicies.PassengerAccess);

        group.MapGet("/me", GetCurrentPassenger)
             .RequireAuthorization(AuthorizationPolicies.PassengerAccess);

        group.MapGet("/{id:guid}", GetPassengerById)
             .RequireAuthorization(AuthorizationPolicies.PassengerAccess);

        group.MapPut("/{id:guid}", UpdatePassenger)
             .RequireAuthorization(AuthorizationPolicies.PassengerAccess);

        group.MapDelete("/{id:guid}", DeletePassenger)
             .RequireAuthorization(AuthorizationPolicies.PassengerAccess);

        return app;
    }

    private static async Task<IResult> RegisterPassenger(
        RegisterPassengerRequest request,
        ISender sender,
        HttpContext http,
        CancellationToken ct)
    {
        var passengerId = http.User.GetPassengerIdOrThrow();

        var dto = await sender.Send(new RegisterPassengerCommand(
            PassengerId: passengerId,
            FirstName: request.FirstName,
            LastName: request.LastName,
            Email: request.Email,
            CountryCode: request.CountryCode,
            PhoneNumber: request.PhoneNumber
        ), ct);

        return Results.Created($"/passengers/{dto.Id}", dto);
    }

    private static async Task<IResult> GetCurrentPassenger(
        ISender sender,
        HttpContext http,
        CancellationToken ct)
    {
        var passengerId = http.User.GetPassengerIdOrThrow();
        var dto = await sender.Send(new GetPassengerByIdQuery(passengerId), ct);
        return dto is null ? Results.NotFound() : Results.Ok(dto);
    }

    private static async Task<IResult> GetPassengerById(
        Guid id,
        ISender sender,
        HttpContext http,
        CancellationToken ct)
    {
        EnforceSelfOrAdmin(http.User, PassengerId.FromGuid(id));

        var dto = await sender.Send(new GetPassengerByIdQuery(PassengerId.FromGuid(id)), ct);
        return dto is null ? Results.NotFound() : Results.Ok(dto);
    }

    private static async Task<IResult> UpdatePassenger(
        Guid id,
        UpdatePassengerRequest request,
        ISender sender,
        HttpContext http,
        CancellationToken ct)
    {
        EnforceSelfOrAdmin(http.User, PassengerId.FromGuid(id));

        var dto = await sender.Send(new UpdatePassengerCommand(
            PassengerId: PassengerId.FromGuid(id),
            FirstName: request.FirstName,
            LastName: request.LastName,
            Email: request.Email,
            CountryCode: request.CountryCode,
            PhoneNumber: request.PhoneNumber
        ), ct);

        return Results.Ok(dto);
    }

    private static async Task<IResult> DeletePassenger(
        Guid id,
        ISender sender,
        HttpContext http,
        CancellationToken ct)
    {
        EnforceSelfOrAdmin(http.User, PassengerId.FromGuid(id));

        await sender.Send(new DeletePassengerCommand(PassengerId.FromGuid(id)), ct);
        return Results.NoContent();
    }

    private static void EnforceSelfOrAdmin(System.Security.Claims.ClaimsPrincipal user, PassengerId routeId)
    {
        if (user.IsAdmin()) return;

        var selfId = user.GetPassengerIdOrThrow();
        if (selfId != routeId)
            throw new UnauthorizedAccessException("You are not allowed to access this passenger.");
    }
}

public sealed record RegisterPassengerRequest(
    string FirstName,
    string LastName,
    string Email,
    string CountryCode,
    string PhoneNumber
);

public sealed record UpdatePassengerRequest(
    string FirstName,
    string LastName,
    string Email,
    string CountryCode,
    string PhoneNumber
);
