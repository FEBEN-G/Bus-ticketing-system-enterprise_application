using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace BuildingBlocks.Web.Auth;

/// <summary>
/// Maps Keycloak realm roles (the <c>realm_access.roles</c> claim) to standard
/// ASP.NET role claims so <c>RequireRole</c>/policies work out of the box.
/// </summary>
public sealed class KeycloakRolesClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var realmAccess = principal.FindFirst("realm_access");
        if (realmAccess is null || principal.Identity is not ClaimsIdentity identity)
        {
            return Task.FromResult(principal);
        }

        try
        {
            using var document = JsonDocument.Parse(realmAccess.Value);
            if (document.RootElement.TryGetProperty("roles", out var roles) &&
                roles.ValueKind == JsonValueKind.Array)
            {
                foreach (var role in roles.EnumerateArray())
                {
                    var roleValue = role.GetString();
                    if (!string.IsNullOrEmpty(roleValue) && !principal.IsInRole(roleValue))
                    {
                        identity.AddClaim(new Claim(ClaimTypes.Role, roleValue));
                    }
                }
            }
        }
        catch (JsonException)
        {
            // Malformed claim: leave the principal untouched rather than failing the request.
        }

        return Task.FromResult(principal);
    }
}
