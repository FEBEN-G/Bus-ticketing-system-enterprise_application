using Microsoft.Extensions.Configuration;

namespace BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// Resolves a Npgsql connection string from <c>ConnectionStrings:Database</c>,
/// or from discrete Render-style <c>DB_HOST</c>/<c>DB_USER</c>/… env vars.
/// </summary>
public static class PostgresConnectionString
{
    public static string Resolve(IConfiguration configuration, string databaseName)
    {
        var configured = configuration.GetConnectionString("Database");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        var host = configuration["DB_HOST"];
        if (string.IsNullOrWhiteSpace(host))
        {
            throw new InvalidOperationException(
                "Connection string 'Database' is not configured, and DB_HOST is missing.");
        }

        var port = configuration["DB_PORT"] ?? "5432";
        var user = configuration["DB_USER"] ?? "postgres";
        var password = configuration["DB_PASSWORD"] ?? string.Empty;
        var database = configuration["DB_NAME"] ?? databaseName;
        var sslMode = configuration["DB_SSL_MODE"] ?? "Prefer";

        return $"Host={host};Port={port};Database={database};Username={user};Password={password};SSL Mode={sslMode};Trust Server Certificate=true";
    }
}
