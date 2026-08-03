using Booking.Application;
using Booking.Infrastructure;
using Booking.Infrastructure.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.UseStructuredLogging("booking-api");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddKeycloakAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddGlobalErrorHandling();
builder.Services.AddDefaultHealthChecks(builder.Configuration);
builder.Services.AddSwaggerWithJwt("Booking API");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseServiceDefaults();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Booking API V1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/bookings", async (CreateBookingCommand command, ISender sender) =>
{
    var bookingId = await sender.Send(command);
    return Results.CreatedAtRoute("GetBooking", new { id = bookingId }, bookingId);
}).RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapGet("/bookings/{id}", async (Guid id, ISender sender) =>
{
    var query = new GetBookingQuery(id);
    var response = await sender.Send(query);
    return Results.Ok(response);
}).WithName("GetBooking").RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapPut("/bookings/{id}/confirm", async (Guid id, ISender sender) =>
{
    await sender.Send(new ConfirmBookingCommand(id));
    return Results.NoContent();
}).RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapPut("/bookings/{id}/cancel", async (Guid id, ISender sender) =>
{
    await sender.Send(new CancelBookingCommand(id));
    return Results.NoContent();
}).RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.Run();
