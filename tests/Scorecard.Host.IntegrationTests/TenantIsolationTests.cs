using Microsoft.EntityFrameworkCore;
using Npgsql;
using Scorecard.Organizations;
using Scorecard.Shared.Kernel;

namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0001, R-2 — sensitive area: Kiracı izolasyonu (ADR 0002).</summary>
[Trait("Category", "Integration")]
public sealed class TenantIsolationTests(PostgresFixture db) : IAsyncLifetime
{
    private readonly Guid _orgA = Guid.CreateVersion7();
    private readonly Guid _orgB = Guid.CreateVersion7();

    public async ValueTask InitializeAsync()
    {
        await SeedAsync(_orgA, "Kurum A");
        await SeedAsync(_orgB, "Kurum B");
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task AC3_other_tenant_invisible_with_app_role_raw_sql()
    {
        await using var connection = await OpenAsync(db.AppConnectionString, _orgA);

        Assert.Equal(0L, await ScalarAsync<long>(connection, "SELECT count(*) FROM organizations WHERE id = @id", _orgB));
        Assert.Equal(1L, await ScalarAsync<long>(connection, "SELECT count(*) FROM organizations WHERE id = @id", _orgA));
    }

    [Fact]
    public async Task AC3_other_tenant_invisible_with_query_filter_ignored()
    {
        var tenant = new TenantContext();
        tenant.Set(_orgA);
        var options = new DbContextOptionsBuilder<OrganizationsDbContext>()
            .UseNpgsql(db.AppConnectionString)
            .AddInterceptors(new TenantConnectionInterceptor(tenant))
            .Options;
        await using var context = new OrganizationsDbContext(options, tenant);

        var visible = await context.Organizations.IgnoreQueryFilters()
            .Where(o => o.Id == _orgA || o.Id == _orgB)
            .Select(o => o.Id)
            .ToListAsync(TestContext.Current.CancellationToken);

        Assert.Equal([_orgA], visible);
    }

    [Fact]
    public async Task AC4_other_tenant_cannot_be_updated_or_deleted()
    {
        await using (var connection = await OpenAsync(db.AppConnectionString, _orgA))
        {
            Assert.Equal(0, await ExecuteAsync(connection, "UPDATE organizations SET name = 'ele geçirildi' WHERE id = @id", _orgB));
            Assert.Equal(0, await ExecuteAsync(connection, "DELETE FROM organizations WHERE id = @id", _orgB));
        }

        await using var owner = await OpenAsync(db.OwnerConnectionString, _orgB);
        Assert.Equal("Kurum B", await ScalarAsync<string>(owner, "SELECT name FROM organizations WHERE id = @id", _orgB));
    }

    [Fact]
    public async Task AC4_no_tenant_context_sees_nothing()
    {
        await using var unset = new NpgsqlConnection(db.AppConnectionString);
        await unset.OpenAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0L, await ScalarAsync<long>(unset, "SELECT count(*) FROM organizations"));

        await using var empty = await OpenAsync(db.AppConnectionString, tenant: null);
        Assert.Equal(0L, await ScalarAsync<long>(empty, "SELECT count(*) FROM organizations"));
    }

    [Fact]
    public async Task AC4_app_role_is_not_owner_and_rls_is_forced()
    {
        await using var connection = await OpenAsync(db.AppConnectionString, tenant: null);

        Assert.Equal("scorecard_owner", await ScalarAsync<string>(connection,
            "SELECT tableowner FROM pg_tables WHERE tablename = 'organizations'"));
        Assert.True(await ScalarAsync<bool>(connection,
            "SELECT relrowsecurity AND relforcerowsecurity FROM pg_class WHERE relname = 'organizations'"));
        Assert.False(await ScalarAsync<bool>(connection,
            "SELECT rolsuper OR rolbypassrls FROM pg_roles WHERE rolname = current_user"));
    }

    private async Task SeedAsync(Guid id, string name)
    {
        await using var owner = await OpenAsync(db.OwnerConnectionString, id);
        await using var insert = new NpgsqlCommand(
            "INSERT INTO organizations (id, name, created_at) VALUES (@id, @name, now())", owner);
        insert.Parameters.AddWithValue("id", id);
        insert.Parameters.AddWithValue("name", name);
        await insert.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }

    private static async Task<NpgsqlConnection> OpenAsync(string connectionString, Guid? tenant)
    {
        var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        var context = new TenantContext();
        if (tenant is { } id)
        {
            context.Set(id);
        }

        await new TenantConnectionInterceptor(context).ConnectionOpenedAsync(connection, null!, TestContext.Current.CancellationToken);
        return connection;
    }

    private static async Task<T> ScalarAsync<T>(NpgsqlConnection connection, string sql, Guid? id = null)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        if (id is { } value)
        {
            command.Parameters.AddWithValue("id", value);
        }

        return (T)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
    }

    private static async Task<int> ExecuteAsync(NpgsqlConnection connection, string sql, Guid id)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);
        return await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }
}
