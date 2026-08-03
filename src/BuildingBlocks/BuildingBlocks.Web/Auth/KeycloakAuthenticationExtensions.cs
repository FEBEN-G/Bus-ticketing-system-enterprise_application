using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace BuildingBlocks.Web.Auth;

public static class KeycloakAuthenticationExtensions
{
    /// <summary>
    /// Configures JWT bearer authentication against Keycloak plus the shared
    /// role-based authorization policies. HTTPS metadata is required outside Development.
    /// </summary>
    public static IServiceCollection AddKeycloakAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var authority = configuration["Keycloak:Authority"];

        // Inside containers the metadata address (http://keycloak:8080/...) can differ from
        // the issuer in tokens obtained via the host (http://localhost:8080/...).
        var validIssuers = new[] { authority, configuration["Keycloak:ValidIssuer"] }
            .Where(issuer => !string.IsNullOrEmpty(issuer))
            .Select(issuer => issuer!)
            .ToArray();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = configuration["Keycloak:Audience"];
                options.RequireHttpsMetadata = !environment.IsDevelopment();
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuers = validIssuers,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    NameClaimType = "preferred_username"
                };
            });

        services.AddSingleton<IClaimsTransformation, KeycloakRolesClaimsTransformation>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.AdminOnly, policy =>
                policy.RequireRole("admin"));

            options.AddPolicy(AuthorizationPolicies.PassengerAccess, policy =>
                policy.RequireRole("passenger", "admin"));

            options.AddPolicy(AuthorizationPolicies.ProviderAccess, policy =>
                policy.RequireRole("provider", "admin"));

            options.AddPolicy(AuthorizationPolicies.AuthenticatedAccess, policy =>
                policy.RequireRole("passenger", "provider", "admin"));
        });

        return services;
    }
}
