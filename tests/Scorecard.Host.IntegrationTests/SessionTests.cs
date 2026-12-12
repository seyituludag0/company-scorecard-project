using System.Net;
using Microsoft.Extensions.Time.Testing;

namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0002, AC-7 and AC-8 — sensitive area: identity.</summary>
[Trait("Category", "Integration")]
public sealed class SessionTests(PostgresFixture db)
{
    [Fact]
    public async Task AC7_session_expires_after_8h_idle_and_slides()
    {
        var clock = new FakeTimeProvider(TimeProvider.System.GetUtcNow());
        await using var client = new AuthClient(db, clock);
        await SignedInAsync(client);

        clock.Advance(TimeSpan.FromHours(7));
        Assert.Equal(HttpStatusCode.OK, await StatusOfMeAsync(client));
        clock.Advance(TimeSpan.FromHours(7)); // 14 h after sign-in, 7 h after the last request
        Assert.Equal(HttpStatusCode.OK, await StatusOfMeAsync(client));

        clock.Advance(TimeSpan.FromHours(8) + TimeSpan.FromMinutes(1));
        Assert.Equal(HttpStatusCode.Unauthorized, await StatusOfMeAsync(client));
    }

    [Fact]
    public async Task AC7_remember_me_lasts_14_days_absolute()
    {
        var clock = new FakeTimeProvider(TimeProvider.System.GetUtcNow());
        await using var client = new AuthClient(db, clock);
        var email = await SignedInAsync(client);
        (await client.LogoutAsync()).Dispose();
        (await client.LoginAsync(email, rememberMe: true)).Dispose();

        clock.Advance(TimeSpan.FromDays(10)); // idle far beyond 8 h
        Assert.Equal(HttpStatusCode.OK, await StatusOfMeAsync(client));
        clock.Advance(TimeSpan.FromDays(4) - TimeSpan.FromMinutes(1));
        Assert.Equal(HttpStatusCode.OK, await StatusOfMeAsync(client));

        clock.Advance(TimeSpan.FromMinutes(2)); // requests did not extend it
        Assert.Equal(HttpStatusCode.Unauthorized, await StatusOfMeAsync(client));
    }

    [Fact]
    public async Task AC7_cookie_flags()
    {
        await using var client = new AuthClient(db);
        var email = Unique();
        (await client.SignUpAsync(email)).Dispose();
        (await client.LogoutAsync()).Dispose();

        using var login = await client.LoginAsync(email);

        var session = Assert.Single(login.Headers.GetValues("Set-Cookie"), c => c.StartsWith("scorecard.session=", StringComparison.Ordinal));
        var flags = session.ToLowerInvariant();
        Assert.Contains("httponly", flags, StringComparison.Ordinal);
        Assert.Contains("secure", flags, StringComparison.Ordinal);
        Assert.Contains("samesite=lax", flags, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AC7_cross_site_post_without_token_is_rejected()
    {
        await using var client = new AuthClient(db);
        var email = await SignedInAsync(client);

        using var logout = await client.PostAsync("/api/auth/logout", new { }, withXsrf: false);
        Assert.Equal((400, "Geçersiz istek.", "auth.antiforgery"), await AuthClient.ProblemAsync(logout));
        Assert.Equal(HttpStatusCode.OK, await StatusOfMeAsync(client));

        using var login = await client.PostAsync("/api/auth/login", new { email, password = "parola-1234", rememberMe = false }, withXsrf: false);
        Assert.Equal(HttpStatusCode.BadRequest, login.StatusCode);
    }

    [Fact]
    public async Task AC8_logout_invalidates_the_old_cookie()
    {
        await using var client = new AuthClient(db);
        await SignedInAsync(client);
        var stolen = new System.Net.CookieContainer();
        foreach (System.Net.Cookie cookie in client.Cookies.GetAllCookies())
        {
            stolen.Add(cookie);
        }

        using var logout = await client.LogoutAsync();
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await StatusOfMeAsync(client));

        using var oldBrowser = client.NewBrowser(stolen);
        using var replay = await oldBrowser.GetAsync("/api/auth/me", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, replay.StatusCode);
    }

    private static string Unique() => $"oturum.{Guid.NewGuid():N}@boreas.com.tr";

    private static async Task<string> SignedInAsync(AuthClient client)
    {
        var email = Unique();
        using var signup = await client.SignUpAsync(email);
        Assert.Equal(HttpStatusCode.Created, signup.StatusCode);
        return email;
    }

    private static async Task<HttpStatusCode> StatusOfMeAsync(AuthClient client)
    {
        using var me = await client.MeAsync();
        return me.StatusCode;
    }
}
