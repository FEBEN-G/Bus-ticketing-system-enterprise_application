using BuildingBlocks.Web;
using BuildingBlocks.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.UseStructuredLogging("gateway");

// Render / compose: override YARP cluster addresses via SERVICES_*_HOST (hostname or full URL).
ApplyServiceHost(builder.Configuration, "booking-cluster", "SERVICES_BOOKING_HOST");
ApplyServiceHost(builder.Configuration, "trip-cluster", "SERVICES_TRIP_HOST");
ApplyServiceHost(builder.Configuration, "busprovider-cluster", "SERVICES_BUSPROVIDER_HOST");
ApplyServiceHost(builder.Configuration, "payment-cluster", "SERVICES_PAYMENT_HOST");
ApplyServiceHost(builder.Configuration, "passenger-cluster", "SERVICES_PASSENGER_HOST");
ApplyServiceHost(builder.Configuration, "notification-cluster", "SERVICES_NOTIFICATION_HOST");
ApplyServiceHost(builder.Configuration, "dispute-cluster", "SERVICES_DISPUTE_HOST");
ApplyServiceHost(builder.Configuration, "rating-cluster", "SERVICES_RATING_HOST");

builder.Services.AddGlobalErrorHandling();
builder.Services.AddAuthorization();
builder.Services.AddHealthChecks();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?.Where(origin => !string.IsNullOrWhiteSpace(origin))
    .ToArray()
    ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        if (allowedOrigins.Length == 0)
        {
            // Safe default for local FE bootstrapping when no origins are configured.
            policy.SetIsOriginAllowed(_ => true)
                .AllowAnyHeader()
                .AllowAnyMethod();
            return;
        }

        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithExposedHeaders("Location", "X-Correlation-ID");
    });
});

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();
app.UseCors("Frontend");

app.MapGet("/api/config", (IConfiguration configuration) => Results.Ok(new
{
    apiBaseUrl = "/",
    keycloak = new
    {
        authority = configuration["Frontend:KeycloakAuthority"]
            ?? "http://localhost:8080/realms/bus-ticketing",
        clientId = configuration["Frontend:KeycloakClientId"] ?? "bus-ticketing-app",
        realm = "bus-ticketing"
    },
    roles = new[] { "admin", "passenger", "provider" }
}));

app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.MapReverseProxy();

app.Run();

static void ApplyServiceHost(ConfigurationManager configuration, string clusterId, string envKey)
{
    var host = Environment.GetEnvironmentVariable(envKey);
    if (string.IsNullOrWhiteSpace(host)) return;

    string address;
    if (host.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
        host.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
    {
        address = host.TrimEnd('/') + "/";
    }
    else if (host.Contains(':'))
    {
        // Render fromService property: hostport → "hostname:port"
        address = $"http://{host}/";
    }
    else
    {
        address = $"http://{host}:8080/";
    }

    configuration[$"ReverseProxy:Clusters:{clusterId}:Destinations:primary:Address"] = address;
}
