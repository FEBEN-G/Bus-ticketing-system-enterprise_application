using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Web.ErrorHandling;

/// <summary>
/// Converts unhandled exceptions into RFC 7807 <see cref="ProblemDetails"/> responses.
/// Validation and domain rule violations map to 400, missing resources to 404,
/// anything else to a sanitized 500 (details are logged, never returned).
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ProblemDetails problemDetails;

        switch (exception)
        {
            case ValidationException validationException:
                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed",
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    Detail = "One or more validation errors occurred."
                };
                problemDetails.Extensions["errors"] = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                _logger.LogWarning("Validation failed for {Path}: {Errors}",
                    httpContext.Request.Path, validationException.Message);
                break;

            case KeyNotFoundException:
                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Resource not found",
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                    Detail = exception.Message
                };
                break;

            case InvalidOperationException or ArgumentException:
                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Request could not be processed",
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    Detail = exception.Message
                };
                _logger.LogWarning(exception, "Business rule violation for {Path}", httpContext.Request.Path);
                break;

            default:
                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "An unexpected error occurred",
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    Detail = "The request could not be completed. Please try again later."
                };
                _logger.LogError(exception, "Unhandled exception for {Path}", httpContext.Request.Path);
                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
