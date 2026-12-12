using Microsoft.EntityFrameworkCore;
using Npgsql;
using Scorecard.Organizations;
using Scorecard.Organizations.Identity;
using Scorecard.Shared.Kernel;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(Scorecard.Host.IntegrationTests.PostgresFixture))]

namespace Scorecard.Host.IntegrationTests;

/// <summary>
/// One fresh PostgreSQL 18 per test run (docs/testing.md, Resource hygiene 5), stopped at the end.
/// Sets up the roles of ADR 0002 and 0004 and applies the migrations as the table owner.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private const string Database = "scorecard";
    private const string OwnerPassword = "owner_test";
    private const string AppPassword = "app_test";
    private const string IdentityPassword = "identity_test";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18-alpine")
        .WithDatabase(Database)
        .Build();

    public string OwnerConnectionString { get; private set; } = string.Empty;

    public string AppConnectionString { get; private set; } = string.Empty;

    public string IdentityConnectionString { get; private set; } = string.Empty;

    /// <summary>Bypasses RLS: for assertions across tenants only, never for the code under test.</summary>
    public string SuperuserConnectionString { get; private set; } = string.Empty;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        var superuser = _container.GetConnectionString();
        SuperuserConnectionString = superuser;

        await using (var connection = new NpgsqlConnection(superuser))
        {
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(
                $"""
                CREATE ROLE scorecard_owner LOGIN PASSWORD '{OwnerPassword}' NOSUPERUSER;
                CREATE ROLE scorecard_app LOGIN PASSWORD '{AppPassword}' NOSUPERUSER NOBYPASSRLS;
                CREATE ROLE scorecard_identity LOGIN PASSWORD '{IdentityPassword}' NOSUPERUSER NOBYPASSRLS;
                ALTER DATABASE {Database} OWNER TO scorecard_owner;
                """,
                connection);
            await command.ExecuteNonQueryAsync();
        }

        OwnerConnectionString = WithUser(superuser, "scorecard_owner", OwnerPassword);
        AppConnectionString = WithUser(superuser, "scorecard_app", AppPassword);
        IdentityConnectionString = WithUser(superuser, "scorecard_identity", IdentityPassword);

        var options = new DbContextOptionsBuilder<OrganizationsDbContext>().UseNpgsql(OwnerConnectionString).Options;
        await using (var db = new OrganizationsDbContext(options, new TenantContext()))
        {
            await db.Database.MigrateAsync();
        }

        // ADR 0004: the identity schema references organizations, so it migrates second.
        var identityOptions = new DbContextOptionsBuilder<IdentityStoreDbContext>()
            .UseNpgsql(OwnerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", IdentityStoreDbContext.Schema))
            .Options;
        await using var identity = new IdentityStoreDbContext(identityOptions);
        await identity.Database.MigrateAsync();
    }

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();

    private static string WithUser(string connectionString, string user, string password) =>
        new NpgsqlConnectionStringBuilder(connectionString) { Username = user, Password = password, Pooling = false }
            .ConnectionString;
}
