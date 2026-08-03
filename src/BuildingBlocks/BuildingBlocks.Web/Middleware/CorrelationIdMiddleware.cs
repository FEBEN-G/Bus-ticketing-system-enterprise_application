using BuildingBlocks.Infrastructure.Http;
using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace BuildingBlocks.Web.Middleware;

/// <summary>
/// Ensures every request carries an <c>X-Correlation-ID</c>, echoes it on the response
/// and pushes it into the log context so log lines across services can be correlated.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = CorrelationHeaders.CorrelationId;

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var value) &&
                            !string.IsNullOrWhiteSpace(value)
            ? value.ToString()
            : Guid.NewGuid().ToString("N");

        context.Items[HeaderName] = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
