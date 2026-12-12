using System.Net;
using System.Net.Http.Json;
using Npgsql;

namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0002, AC-10 — sensitive area: tenant isolation.</summary>
[Trait("Category", "Integration")]
public sealed class TenantContextTests(PostgresFixture db)
{
    [Fact]
    public async Task AC10_tenant_comes_from_session_not_request()
    {
        await using var a = new AuthClient(db);
        await using var b = new AuthClient(db);
        var (_, orgB) = await SignUpAsync(b, "Kurum B");
        await SignUpAsync(a, "Kurum A");

        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/auth/me?org_id={orgB}&orgId={orgB}");
        request.Headers.Add("X-Org-Id", orgB.ToString());
        using var me = await a.Http.SendAsync(request, TestContext.Current.CancellationToken);

        var user = await me.Content.ReadFromJsonAsync<Me>(TestContext.Current.CancellationToken);
        Assert.Equal("Kurum A", user!.OrgName);
    }

    [Fact]
    public async Task AC10_other_org_is_404()
    {
        await using var a = new AuthClient(db);
        await using var b = new AuthClient(db);
        var (_, orgA) = await SignUpAsync(a, "Kurum A");
        var (_, orgB) = await SignUpAsync(b, "Kurum B");

        using var own = await a.Http.GetAsync($"/api/organizations/{orgA}", TestContext.Current.CancellationToken);
        using var other = await a.Http.GetAsync($"/api/organizations/{orgB}?org_id={orgB}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task L3_identity_role_cannot_touch_migration_history_and_app_role_cannot_reach_users()
    {
        await using var connection = new NpgsqlConnection(db.SuperuserConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);

        async Task<bool> CanAsync(string role, string table, string privilege)
        {
            await using var command = new NpgsqlCommand("SELECT has_table_privilege(@role, @table, @privilege)", connection);
            command.Parameters.AddWithValue("role", role);
            command.Parameters.AddWithValue("table", table);
            command.Parameters.AddWithValue("privilege", privilege);
            return (bool)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
        }

        foreach (var privilege in new[] { "SELECT", "INSERT", "UPDATE", "DELETE" })
        {
            Assert.False(await CanAsync("scorecard_identity", "identity.\"__EFMigrationsHistory\"", privilege), privilege);
            Assert.False(await CanAsync("scorecard_app", "identity.\"AspNetUsers\"", privilege), privilege);
            Assert.True(await CanAsync("scorecard_identity", "identity.\"AspNetUsers\"", privilege), privilege);
        }
    }

    private async Task<(string Email, Guid OrgId)> SignUpAsync(AuthClient client, string orgName)
    {
        var email = $"kiraci.{Guid.NewGuid():N}@boreas.com.tr";
        using var signup = await client.SignUpAsync(email, orgName: orgName);
        Assert.Equal(HttpStatusCode.Created, signup.StatusCode);

        await using var connection = new NpgsqlConnection(db.SuperuserConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new NpgsqlCommand("""SELECT "OrgId" FROM identity."AspNetUsers" WHERE "Email" = @p""", connection);
        command.Parameters.AddWithValue("p", email);
        return (email, (Guid)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!);
    }

    private sealed record Me(string DisplayName, string Email, string Role, string OrgName);
}
