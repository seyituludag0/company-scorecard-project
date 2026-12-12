using System.Net;
using System.Net.Http.Json;
using Npgsql;

namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0002, AC-1…AC-3 — sensitive areas: identity, tenant isolation.</summary>
[Trait("Category", "Integration")]
public sealed class SignupTests(PostgresFixture db)
{
    [Fact]
    public async Task AC1_signup_creates_org_and_owner_and_signs_in()
    {
        await using var client = new AuthClient(db);
        var email = Unique("selim");

        using var signup = await client.SignUpAsync(email, orgName: "Boreas Mühendislik A.Ş.", displayName: "Selim Boreas");
        Assert.Equal(HttpStatusCode.Created, signup.StatusCode);

        using var me = await client.MeAsync();
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var user = await me.Content.ReadFromJsonAsync<Me>(TestContext.Current.CancellationToken);
        Assert.Equal(new Me("Selim Boreas", email, "Owner", "Boreas Mühendislik A.Ş."), user);

        var orgId = await ScalarAsync<Guid>("""SELECT "OrgId" FROM identity."AspNetUsers" WHERE "Email" = @p""", email);
        Assert.Equal("Boreas Mühendislik A.Ş.", await ScalarAsync<string>("SELECT name FROM organizations WHERE id = @p", orgId));
    }

    [Fact]
    public async Task AC1_failure_creates_neither_org_nor_user()
    {
        await using var client = new AuthClient(db);
        var email = Unique("ilk");
        (await client.SignUpAsync(email, orgName: "İlk Kurum")).Dispose();
        var marker = $"Yarım Kalan {Guid.NewGuid():N}";

        await using var second = new AuthClient(db);
        using var response = await second.SignUpAsync(email, orgName: marker);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0L, await ScalarAsync<long>("SELECT count(*) FROM organizations WHERE name = @p", marker));
        Assert.Equal(1L, await ScalarAsync<long>("""SELECT count(*) FROM identity."AspNetUsers" WHERE "NormalizedEmail" = upper(@p)""", email));
    }

    [Theory]
    [InlineData("", "Kurum", "a@b.co", "parola-1234", "displayName")]
    [InlineData("Ad", " ", "a@b.co", "parola-1234", "orgName")]
    [InlineData("Ad", "Kurum", "", "parola-1234", "email")]
    [InlineData("Ad", "Kurum", "e-posta-degil", "parola-1234", "email")]
    [InlineData("Ad", "Kurum", "257", "parola-1234", "email")]
    [InlineData("Ad", "Kurum", "a@b.co", "kisa-9chr", "password")]
    [InlineData("Ad", "Kurum", "a@b.co", "129", "password")]
    [InlineData("201", "Kurum", "a@b.co", "parola-1234", "displayName")]
    [InlineData("Ad", "201", "a@b.co", "parola-1234", "orgName")]
    public async Task AC2_invalid_fields_are_rejected_per_field(string displayName, string orgName, string email, string password, string field)
    {
        displayName = displayName == "201" ? new string('a', 201) : displayName;
        orgName = orgName == "201" ? new string('k', 201) : orgName == "Kurum" ? $"Kurum {Guid.NewGuid():N}" : orgName;
        password = password == "129" ? new string('p', 129) : password;
        email = email == "a@b.co" ? Unique("alan") : email == "257" ? new string('a', 243) + "@boreas.com.tr" : email;
        await using var client = new AuthClient(db);

        using var response = await client.SignUpAsync(email, password, orgName, displayName);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<Validation>(TestContext.Current.CancellationToken);
        Assert.Equal([field], problem!.Errors.Keys);
        Assert.Equal(0L, await ScalarAsync<long>("SELECT count(*) FROM organizations WHERE name = @p", orgName));
    }

    [Fact]
    public async Task AC3_existing_email_any_case_is_rejected()
    {
        await using var client = new AuthClient(db);
        var local = $"ilker.{Guid.NewGuid():N}";
        (await client.SignUpAsync($"{local}@boreas.com.tr")).Dispose();

        await using var other = new AuthClient(db);
        using var response = await other.SignUpAsync($"  {local.ToUpperInvariant()}@BOREAS.COM.TR ");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<Validation>(TestContext.Current.CancellationToken);
        Assert.Equal(["Bu e-posta ile kayıt yapılamıyor."], problem!.Errors["email"]);
    }

    [Fact]
    public async Task AC3_concurrent_signups_same_email_one_wins()
    {
        var email = Unique("yaris");
        await using var a = new AuthClient(db);
        await using var b = new AuthClient(db);

        var responses = await Task.WhenAll(a.SignUpAsync(email, orgName: "Yarış A"), b.SignUpAsync(email, orgName: "Yarış B"));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.BadRequest);
        Assert.Equal(1L, await ScalarAsync<long>("""SELECT count(*) FROM identity."AspNetUsers" WHERE "NormalizedEmail" = upper(@p)""", email));
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }

    private static string Unique(string name) => $"{name}.{Guid.NewGuid():N}@boreas.com.tr";

    private async Task<T> ScalarAsync<T>(string sql, object parameter)
    {
        await using var connection = new NpgsqlConnection(db.SuperuserConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("p", parameter);
        return (T)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
    }

    private sealed record Me(string DisplayName, string Email, string Role, string OrgName);

    private sealed record Validation(Dictionary<string, string[]> Errors);
}
