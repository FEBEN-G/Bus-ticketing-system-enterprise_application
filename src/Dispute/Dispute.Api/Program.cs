using Dispute.Application;
using Dispute.Infrastructure;
using Dispute.Infrastructure.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.UseStructuredLogging("dispute-api");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddKeycloakAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddGlobalErrorHandling();
builder.Services.AddDefaultHealthChecks(builder.Configuration);
builder.Services.AddSwaggerWithJwt("Dispute API");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DisputeDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseServiceDefaults();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Dispute API V1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/disputes", async (OpenDisputeCommand command, ISender sender) =>
{
    var disputeId = await sender.Send(command);
    return Results.CreatedAtRoute("GetDispute", new { id = disputeId }, disputeId);
}).RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapGet("/disputes/user/{userId}", async (Guid userId, ISender sender) =>
{
    var query = new GetUserDisputesQuery(userId);
    var response = await sender.Send(query);
    return Results.Ok(response);
}).RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapGet("/disputes/{id:guid}", async (Guid id, ISender sender) =>
{
    var query = new GetDisputeByIdQuery(id);
    var response = await sender.Send(query);
    return response is not null ? Results.Ok(response) : Results.NotFound();
}).WithName("GetDispute").RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapPost("/disputes/{id:guid}/messages", async (Guid id, AddDisputeMessageCommand command, ISender sender) =>
{
    if (id != command.DisputeId) return Results.BadRequest("ID mismatch");
    await sender.Send(command);
    return Results.NoContent();
}).RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapPut("/disputes/{id:guid}/status", async (Guid id, ChangeDisputeStatusCommand command, ISender sender) =>
{
    if (id != command.DisputeId) return Results.BadRequest("ID mismatch");
    await sender.Send(command);
    return Results.NoContent();
}).RequireAuthorization(AuthorizationPolicies.AdminOnly);

app.Run();
