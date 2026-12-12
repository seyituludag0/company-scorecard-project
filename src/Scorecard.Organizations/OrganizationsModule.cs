using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;
using Scorecard.Shared.Kernel;

namespace Scorecard.Organizations;

public static class OrganizationsModule
{
    /// <summary>Readiness budget for the database check (spec 0001, AC-2).</summary>
    public static readonly TimeSpan DatabaseCheckTimeout = TimeSpan.FromSeconds(2);

    /// <param name="connectionString">The application role's connection — never the table owner's (ADR 0002).</param>
    public static IServiceCollection AddOrganizations(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.TryAddScoped<TenantContext>();
        services.TryAddScoped<TenantConnectionInterceptor>();
        services.AddDbContext<OrganizationsDbContext>((provider, options) => options
            .UseNpgsql(connectionString)
            .AddInterceptors(provider.GetRequiredService<TenantConnectionInterceptor>()));

        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", HealthStatus.Unhealthy, tags: [], timeout: DatabaseCheckTimeout);

        return services;
    }

    /// <remarks>
    /// Opens its own connection with Npgsql's connect timeout set to the budget: Npgsql does not stop a
    /// hanging startup handshake on cancellation, so the health service's timeout alone would wait for
    /// the default 15 s (found by AC-2's hanging-server test).
    /// </remarks>
    private sealed class DatabaseHealthCheck(OrganizationsDbContext db) : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var builder = new NpgsqlConnectionStringBuilder(db.Database.GetConnectionString())
            {
                Timeout = (int)DatabaseCheckTimeout.TotalSeconds,
            };

            try
            {
                await using var connection = new NpgsqlConnection(builder.ConnectionString);
                await connection.OpenAsync(cancellationToken);
                return HealthCheckResult.Healthy();
            }
            catch (NpgsqlException)
            {
                return HealthCheckResult.Unhealthy();
            }
            catch (TimeoutException)
            {
                return HealthCheckResult.Unhealthy();
            }
        }
    }
}
