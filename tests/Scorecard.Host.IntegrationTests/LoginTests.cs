using System.Net;
using Microsoft.Extensions.Time.Testing;
using Npgsql;

namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0002, AC-4…AC-6 — sensitive area: identity.</summary>
[Trait("Category", "Integration")]
public sealed class LoginTests(PostgresFixture db)
{
    [Fact]
    public async Task AC4_valid_credentials_sign_in()
    {
        await using var client = new AuthClient(db);
        var email = await RegisteredAsync(client);

        using var login = await client.LoginAsync(email);

        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        using var me = await client.MeAsync();
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
    }

    [Fact]
    public async Task AC4_wrong_password_and_unknown_email_answer_alike()
    {
        await using var client = new AuthClient(db);
        var email = await RegisteredAsync(client);

        using var wrongPassword = await client.LoginAsync(email, "yanlis-parola-1");
        using var unknownEmail = await client.LoginAsync(Unique("yok"), "yanlis-parola-1");

        var expected = (401, "E-posta veya parola hatalı.", "auth.invalid_credentials");
        Assert.Equal(expected, await AuthClient.ProblemAsync(wrongPassword));
        Assert.Equal(expected, await AuthClient.ProblemAsync(unknownEmail));
    }

    [Fact]
    public async Task AC5_five_failures_lock_for_15_minutes()
    {
        await using var client = new AuthClient(db);
        var email = await RegisteredAsync(client);

        for (var i = 1; i <= 4; i++)
        {
            using var failure = await client.LoginAsync(email, "yanlis-parola-1");
            Assert.Equal(HttpStatusCode.Unauthorized, failure.StatusCode);
        }

        using var fifth = await client.LoginAsync(email, "yanlis-parola-1");
        Assert.Equal((423, "Çok fazla başarısız deneme.", "auth.locked"), await AuthClient.ProblemAsync(fifth));
        using var rightPasswordWhileLocked = await client.LoginAsync(email);
        Assert.Equal(HttpStatusCode.Locked, rightPasswordWhileLocked.StatusCode);

        // Identity's lockout uses the system clock: the stored end proves the 15 minutes,
        // and moving it to the past proves the lock lifts.
        var lockoutEnd = await ScalarAsync<DateTime>("""SELECT "LockoutEnd" FROM identity."AspNetUsers" WHERE "Email" = @p""", email);
        Assert.InRange(new DateTimeOffset(lockoutEnd, TimeSpan.Zero) - TimeProvider.System.GetUtcNow(), TimeSpan.FromMinutes(14), TimeSpan.FromMinutes(15));
        await ExecuteAsync("""UPDATE identity."AspNetUsers" SET "LockoutEnd" = now() - interval '1 second' WHERE "Email" = @p""", email);

        using var afterLock = await client.LoginAsync(email);
        Assert.Equal(HttpStatusCode.NoContent, afterLock.StatusCode);
        Assert.Equal(0, await ScalarAsync<int>("""SELECT "AccessFailedCount" FROM identity."AspNetUsers" WHERE "Email" = @p""", email));
    }

    [Fact]
    public async Task AC5_successful_sign_in_resets_the_failure_count()
    {
        await using var client = new AuthClient(db);
        var email = await RegisteredAsync(client);

        for (var i = 1; i <= 4; i++)
        {
            (await client.LoginAsync(email, "yanlis-parola-1")).Dispose();
        }

        using (var success = await client.LoginAsync(email))
        {
            Assert.Equal(HttpStatusCode.NoContent, success.StatusCode);
        }

        Assert.Equal(0, await ScalarAsync<int>("""SELECT "AccessFailedCount" FROM identity."AspNetUsers" WHERE "Email" = @p""", email));
        (await client.LogoutAsync()).Dispose();

        // Without the reset, the first of these would be the fifth failure and lock the account.
        for (var i = 1; i <= 4; i++)
        {
            using var failure = await client.LoginAsync(email, "yanlis-parola-1");
            Assert.Equal(HttpStatusCode.Unauthorized, failure.StatusCode);
        }
    }

    [Fact]
    public async Task AC5_unknown_email_locks_alike()
    {
        var clock = new FakeTimeProvider(TimeProvider.System.GetUtcNow());
        await using var client = new AuthClient(db, clock);
        var email = Unique("hayalet");

        for (var i = 1; i <= 4; i++)
        {
            using var failure = await client.LoginAsync(email, "yanlis-parola-1");
            Assert.Equal(HttpStatusCode.Unauthorized, failure.StatusCode);
        }

        using var fifth = await client.LoginAsync(email, "yanlis-parola-1");
        Assert.Equal((423, "Çok fazla başarısız deneme.", "auth.locked"), await AuthClient.ProblemAsync(fifth));

        clock.Advance(TimeSpan.FromMinutes(15));
        using var afterLock = await client.LoginAsync(email, "yanlis-parola-1");
        Assert.Equal(HttpStatusCode.Unauthorized, afterLock.StatusCode);
    }

    [Fact]
    public async Task M1_an_email_longer_than_256_characters_is_refused_like_a_wrong_password()
    {
        await using var client = new AuthClient(db);

        using var response = await client.LoginAsync(new string('a', 300) + "@boreas.com.tr", "yanlis-parola-1");

        Assert.Equal((401, "E-posta veya parola hatalı.", "auth.invalid_credentials"), await AuthClient.ProblemAsync(response));
    }

    [Fact]
    public async Task AC6_more_than_10_attempts_per_minute_are_limited()
    {
        await using var client = new AuthClient(db, rateLimitWindowSeconds: 2);
        var email = Unique("hizli");

        for (var i = 1; i <= 10; i++)
        {
            using var attempt = await client.LoginAsync(email, "yanlis-parola-1");
            Assert.NotEqual(HttpStatusCode.TooManyRequests, attempt.StatusCode);
        }

        using var eleventh = await client.LoginAsync(email, "yanlis-parola-1");
        Assert.Equal((429, "Çok fazla deneme.", "auth.rate_limited"), await AuthClient.ProblemAsync(eleventh));
        using var signup = await client.SignUpAsync(Unique("hizli-kayit"));
        Assert.Equal(HttpStatusCode.TooManyRequests, signup.StatusCode);

        await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);
        using var afterWindow = await client.LoginAsync(email, "yanlis-parola-1");
        Assert.NotEqual(HttpStatusCode.TooManyRequests, afterWindow.StatusCode);
    }

    private static string Unique(string name) => $"{name}.{Guid.NewGuid():N}@boreas.com.tr";

    /// <summary>A registered account, signed out again: the test starts without a session.</summary>
    private static async Task<string> RegisteredAsync(AuthClient client)
    {
        var email = Unique("kayitli");
        using (var signup = await client.SignUpAsync(email))
        {
            Assert.Equal(HttpStatusCode.Created, signup.StatusCode);
        }

        using var logout = await client.LogoutAsync();
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        return email;
    }

    private async Task<T> ScalarAsync<T>(string sql, string email)
    {
        await using var connection = new NpgsqlConnection(db.SuperuserConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("p", email);
        return (T)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
    }

    private async Task ExecuteAsync(string sql, string email)
    {
        await using var connection = new NpgsqlConnection(db.SuperuserConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("p", email);
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }
}
