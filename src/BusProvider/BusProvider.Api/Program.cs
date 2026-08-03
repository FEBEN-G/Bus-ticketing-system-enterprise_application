using BusProvider.Application;
using BusProvider.Application.Commands.BusProviders;
using BusProvider.Application.Commands.Buses;
using BusProvider.Application.Commands.Routes;
using BusProvider.Application.Commands.Schedules;
using BusProvider.Application.DTOs;
using BusProvider.Application.Queries.BusProviders;
using BusProvider.Application.Queries.Buses;
using BusProvider.Application.Queries.Routes;
using BusProvider.Application.Queries.Schedules;
using BusProvider.Infrastructure;
using BusProvider.Infrastructure.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.UseStructuredLogging("busprovider-api");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddKeycloakAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddGlobalErrorHandling();
builder.Services.AddDefaultHealthChecks(builder.Configuration);
builder.Services.AddSwaggerWithJwt("BusProvider API");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BusProviderDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseServiceDefaults();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "BusProvider API V1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

var busProviders = app.MapGroup("/bus-providers").WithTags("Bus Providers");

busProviders.MapGet("", async (ISender sender, CancellationToken ct) =>
{
    var providers = await sender.Send(new ListBusProvidersQuery(), ct);
    return Results.Ok(providers);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

busProviders.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var provider = await sender.Send(new GetBusProviderQuery(id), ct);
    return provider is null ? Results.NotFound() : Results.Ok(provider);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

busProviders.MapPost("", async (RegisterBusProviderRequest request, ISender sender, CancellationToken ct) =>
{
    var id = await sender.Send(new RegisterBusProviderCommand(request.Name, request.Email, request.PhoneNumber, request.Address), ct);
    return Results.Created($"/bus-providers/{id}", new { id });
}).RequireAuthorization(AuthorizationPolicies.AdminOnly);

busProviders.MapPut("/{id:guid}", async (Guid id, UpdateBusProviderRequest request, ISender sender, CancellationToken ct) =>
{
    var updated = await sender.Send(new UpdateBusProviderCommand(id, request.Name, request.Email, request.PhoneNumber, request.Address), ct);
    return updated ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.AdminOnly);

busProviders.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var deleted = await sender.Send(new DeleteBusProviderCommand(id), ct);
    return deleted ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.AdminOnly);

var buses = app.MapGroup("/buses").WithTags("Buses");

buses.MapGet("", async (Guid? providerId, ISender sender, CancellationToken ct) =>
{
    var result = await sender.Send(new ListBusesQuery(providerId), ct);
    return Results.Ok(result);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

buses.MapPost("", async (CreateBusRequest request, ISender sender, CancellationToken ct) =>
{
    var id = await sender.Send(new CreateBusCommand(request.ProviderId, request.BusNumber, request.BusType, request.SeatCapacity), ct);
    return Results.Created($"/buses/{id}", new { id });
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

buses.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var bus = await sender.Send(new GetBusQuery(id), ct);
    return bus is null ? Results.NotFound() : Results.Ok(bus);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

buses.MapPut("/{id:guid}", async (Guid id, UpdateBusRequest request, ISender sender, CancellationToken ct) =>
{
    var updated = await sender.Send(new UpdateBusCommand(id, request.BusNumber, request.BusType, request.SeatCapacity), ct);
    return updated ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

buses.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var deleted = await sender.Send(new DeleteBusCommand(id), ct);
    return deleted ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

var routes = app.MapGroup("/routes").WithTags("Routes");

routes.MapGet("", async (Guid? busId, ISender sender, CancellationToken ct) =>
{
    var result = await sender.Send(new ListRoutesQuery(busId), ct);
    return Results.Ok(result);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

routes.MapPost("", async (CreateRouteRequest request, ISender sender, CancellationToken ct) =>
{
    var id = await sender.Send(new CreateRouteCommand(request.BusId, request.Start, request.End, request.DistanceKm), ct);
    return Results.Created($"/routes/{id}", new { id });
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

routes.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var route = await sender.Send(new GetRouteQuery(id), ct);
    return route is null ? Results.NotFound() : Results.Ok(route);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

routes.MapPut("/{id:guid}", async (Guid id, UpdateRouteRequest request, ISender sender, CancellationToken ct) =>
{
    var updated = await sender.Send(new UpdateRouteCommand(id, request.Start, request.End, request.DistanceKm), ct);
    return updated ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

routes.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var deleted = await sender.Send(new DeleteRouteCommand(id), ct);
    return deleted ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

var schedules = app.MapGroup("/schedules").WithTags("Schedules");

schedules.MapGet("", async (Guid? busId, Guid? routeId, ISender sender, CancellationToken ct) =>
{
    var result = await sender.Send(new ListSchedulesQuery(busId, routeId), ct);
    return Results.Ok(result);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

schedules.MapPost("", async (CreateScheduleRequest request, ISender sender, CancellationToken ct) =>
{
    var id = await sender.Send(new CreateScheduleCommand(request.BusId, request.RouteId, request.TripDate, request.Departure, request.Arrival, request.SeatsAvailable), ct);
    return Results.Created($"/schedules/{id}", new { id });
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

schedules.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var schedule = await sender.Send(new GetScheduleQuery(id), ct);
    return schedule is null ? Results.NotFound() : Results.Ok(schedule);
}).RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

schedules.MapPut("/{id:guid}", async (Guid id, UpdateScheduleRequest request, ISender sender, CancellationToken ct) =>
{
    var updated = await sender.Send(new UpdateScheduleCommand(id, request.TripDate, request.Departure, request.Arrival, request.SeatsAvailable), ct);
    return updated ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

schedules.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
{
    var deleted = await sender.Send(new DeleteScheduleCommand(id), ct);
    return deleted ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(AuthorizationPolicies.ProviderAccess);

app.Run();
