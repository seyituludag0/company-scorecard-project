using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;
using Scorecard.Organizations.Identity;
using Scorecard.Shared.Kernel;

namespace Scorecard.Organizations;

public static class OrganizationsModule
{
    /// <summary>Readiness budget for the database check (spec 0001, AC-2).</summary>
    public static readonly TimeSpan DatabaseCheckTimeout = TimeSpan.FromSeconds(2);

    /// <summary>Session claim: the user's organization, the tenant of every request (spec 0002, R-7).</summary>
    public const string OrgIdClaim = "org_id";

    /// <summary>Session claim: the user's display name.</summary>
    public const string DisplayNameClaim = "display_name";

    /// <param name="connectionString">The application role's connection — never the table owner's (ADR 0002).</param>
    /// <param name="identityConnectionString">The scorecard_identity role's connection (ADR 0004).</param>
    public static IServiceCollection AddOrganizations(
        this IServiceCollection services, string connectionString, string identityConnectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(identityConnectionString);

        services.TryAddSingleton(TimeProvider.System);

        services.TryAddScoped<TenantContext>();
        services.TryAddScoped<TenantConnectionInterceptor>();
        services.AddDbContext<OrganizationsDbContext>((provider, options) => options
            .UseNpgsql(connectionString)
            .AddInterceptors(provider.GetRequiredService<TenantConnectionInterceptor>()));

        services.AddSingleton(new IdentityConnection(identityConnectionString));
        services.AddDbContext<IdentityStoreDbContext>(options => options.UseNpgsql(
            identityConnectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", IdentityStoreDbContext.Schema)));
        services.AddIdentityCore<AppUser>(options =>
            {
                // docs/security.md: at least 10 characters, no composition rules; length limits are checked at sign-up.
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 1;
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = string.Empty; // the user name is the e-mail
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = UnknownAccountLockout.MaxFailures;
                options.Lockout.DefaultLockoutTimeSpan = UnknownAccountLockout.LockDuration;
            })
            .AddEntityFrameworkStores<IdentityStoreDbContext>()
            .AddSignInManager()
            .AddClaimsPrincipalFactory<SessionClaimsFactory>();
        services.AddSingleton<ILookupNormalizer, EmailLookupNormalizer>();
        services.AddSingleton<UnknownAccountLockout>();
        services.AddScoped<SignupService>();

        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", HealthStatus.Unhealthy, tags: [], timeout: DatabaseCheckTimeout);

        return services;
    }

    /// <summary>Maps the module's HTTP endpoints: authentication (spec 0002) and organization records.</summary>
    public static IEndpointRouteBuilder MapOrganizations(this IEndpointRouteBuilder app)
    {
        AuthEndpoints.Map(app);
        OrganizationEndpoints.Map(app);
        return app;
    }

    /// <summary>The rate-limit policy name of the sign-up and sign-in endpoints (spec 0002, AC-6).</summary>
    public const string AuthRateLimitPolicy = AuthEndpoints.RateLimitPolicy;

    /// <summary>Identity lookups use the invariant-culture e-mail rule (spec 0002, AC-3).</summary>
    private sealed class EmailLookupNormalizer : ILookupNormalizer
    {
        public string? NormalizeName(string? name) => name is null ? null : AppUser.NormalizeEmail(name);

        public string? NormalizeEmail(string? email) => email is null ? null : AppUser.NormalizeEmail(email);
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
