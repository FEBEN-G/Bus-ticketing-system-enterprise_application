using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Infrastructure.Http;

/// <summary>
/// Forwards the caller's bearer token and correlation ID on outgoing
/// service-to-service HTTP calls.
/// </summary>
public sealed class AuthorizationForwardingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthorizationForwardingHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is not null)
        {
            var authorization = httpContext.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrEmpty(authorization) && request.Headers.Authorization is null)
            {
                request.Headers.TryAddWithoutValidation("Authorization", authorization);
            }

            if (httpContext.Items[CorrelationHeaders.CorrelationId] is string correlationId)
            {
                request.Headers.TryAddWithoutValidation(CorrelationHeaders.CorrelationId, correlationId);
            }
        }

        return base.SendAsync(request, cancellationToken);
    }
}
