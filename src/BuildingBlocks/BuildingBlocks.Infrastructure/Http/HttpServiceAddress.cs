using Microsoft.Extensions.Configuration;

namespace BuildingBlocks.Infrastructure.Http;

public static class HttpServiceAddress
{
    /// <summary>
    /// Builds a BaseAddress from a full URL or a Render <c>host:port</c> value.
    /// </summary>
    public static Uri Require(IConfiguration configuration, string key)
    {
        var raw = configuration[key];
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw new InvalidOperationException($"{key} is not configured.");
        }

        raw = raw.Trim();
        if (!raw.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !raw.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            raw = "http://" + raw;
        }

        if (!raw.EndsWith('/'))
        {
            raw += "/";
        }

        return new Uri(raw);
    }
}
