using BuildingBlocks.Web;
using BuildingBlocks.Web.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application;
using Payment.Application.Abstractions;
using Payment.Application.Commands.ConfirmPayment;
using Payment.Application.Commands.CreatePayment;
using Payment.Application.Commands.FailPayment;
using Payment.Application.Commands.SetPaymentDetails;
using Payment.Application.Commands.SubmitReceipt;
using Payment.Application.DTOs;
using Payment.Application.Queries.GetPaymentByBookingId;
using Payment.Application.Queries.GetPaymentById;
using Payment.Application.Queries.ListPaymentsByStatus;
using Payment.Domain.Repositories;
using Payment.Infrastructure;
using Payment.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.UseStructuredLogging("payment-api");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddKeycloakAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddGlobalErrorHandling();
builder.Services.AddDefaultHealthChecks(builder.Configuration);
builder.Services.AddSwaggerWithJwt("Payment API");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseServiceDefaults();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Payment API V1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/payments", async (PaymentDto dto, ISender sender) =>
{
    var command = new CreatePaymentCommand(
        dto.BookingId,
        dto.Amount,
        dto.Currency
    );

    var result = await sender.Send(command);
    return Results.Ok(result);
})
.WithName("CreatePayment")
.RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapGet("/payments/{id:guid}", async (Guid id, ISender sender) =>
{
    var result = await sender.Send(new GetPaymentByIdQuery(id));
    return result is not null ? Results.Ok(result) : Results.NotFound();
})
.WithName("GetPaymentById")
.RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

app.MapGet("/payments/by-booking/{bookingId:guid}", async (Guid bookingId, ISender sender) =>
{
    var result = await sender.Send(new GetPaymentByBookingIdQuery(bookingId));
    return result is not null ? Results.Ok(result) : Results.NotFound();
})
.WithName("GetPaymentByBookingId")
.RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapGet("/payments", async (string? status, ISender sender) =>
{
    var filter = string.IsNullOrWhiteSpace(status) ? "UnderReview" : status;
    var result = await sender.Send(new ListPaymentsByStatusQuery(filter));
    return Results.Ok(result);
})
.WithName("ListPayments")
.RequireAuthorization(AuthorizationPolicies.AdminOnly);

app.MapPut("/payments/{id:guid}/details", async (Guid id, SetPaymentDetailsRequest body, ISender sender) =>
{
    var result = await sender.Send(new SetPaymentDetailsCommand(
        id,
        body.Method,
        body.PayerAccount,
        body.PayerName));
    return Results.Ok(result);
})
.WithName("SetPaymentDetails")
.RequireAuthorization(AuthorizationPolicies.PassengerAccess);

// Alias — some proxies mishandle PUT; POST is reliable through the gateway.
app.MapPost("/payments/{id:guid}/details", async (Guid id, SetPaymentDetailsRequest body, ISender sender) =>
{
    var result = await sender.Send(new SetPaymentDetailsCommand(
        id,
        body.Method,
        body.PayerAccount,
        body.PayerName));
    return Results.Ok(result);
})
.WithName("SetPaymentDetailsPost")
.RequireAuthorization(AuthorizationPolicies.PassengerAccess);

app.MapPost("/payments/{id:guid}/receipt", async (Guid id, HttpRequest request, ISender sender) =>
{
    if (!request.HasFormContentType)
    {
        return Results.BadRequest(new { detail = "Send the receipt as multipart form data with a 'file' field." });
    }

    var form = await request.ReadFormAsync();
    var file = form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
    if (file is null || file.Length == 0)
    {
        return Results.BadRequest(new { detail = "Attach a receipt image or PDF as 'file'." });
    }

    await using var stream = file.OpenReadStream();
    var result = await sender.Send(new SubmitReceiptCommand(
        id,
        stream,
        file.ContentType,
        file.FileName,
        form["method"].ToString(),
        form["payerAccount"].ToString(),
        form["payerName"].ToString()));

    return Results.Ok(result);
})
.DisableAntiforgery()
.WithName("SubmitPaymentReceipt")
.RequireAuthorization(AuthorizationPolicies.PassengerAccess)
.Accepts<IFormFile>("multipart/form-data");

app.MapGet("/payments/{id:guid}/receipt", async (
    Guid id,
    IPaymentRepository repository,
    IReceiptStorage storage) =>
{
    var payment = await repository.GetByIdAsync(id);
    if (payment is null) return Results.NotFound();
    if (!payment.HasReceipt || payment.ReceiptPath is null) return Results.NotFound();

    var opened = await storage.OpenReadAsync(payment.ReceiptPath, payment.ReceiptContentType);
    if (opened is null) return Results.NotFound();

    var (stream, contentType) = opened.Value;
    // Force a usable content type so browsers/admin preview can render the image.
    var type = string.IsNullOrWhiteSpace(contentType) || contentType == "application/octet-stream"
        ? "image/png"
        : contentType;
    return Results.File(stream, type, fileDownloadName: Path.GetFileName(payment.ReceiptPath), enableRangeProcessing: true);
})
.WithName("GetPaymentReceipt")
.RequireAuthorization(AuthorizationPolicies.AuthenticatedAccess);

app.MapPut("/payments/{id:guid}/confirm", async (Guid id, ISender sender) =>
{
    var ok = await sender.Send(new ConfirmPaymentCommand(id));
    return ok ? Results.NoContent() : Results.NotFound();
})
.WithName("ConfirmPayment")
.RequireAuthorization(AuthorizationPolicies.AdminOnly);

app.MapPut("/payments/{id:guid}/fail", async (Guid id, FailPaymentRequest? body, ISender sender) =>
{
    var ok = await sender.Send(new FailPaymentCommand(id, body?.Reason));
    return ok ? Results.NoContent() : Results.NotFound();
})
.WithName("FailPayment")
.RequireAuthorization(AuthorizationPolicies.AdminOnly);

app.Run();

internal sealed record FailPaymentRequest(string? Reason);

internal sealed record SetPaymentDetailsRequest(string Method, string PayerAccount, string? PayerName);
