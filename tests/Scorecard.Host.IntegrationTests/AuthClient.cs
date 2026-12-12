using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Scorecard.Host.IntegrationTests;

/// <summary>
/// A browser-like client for spec 0002: its own Host (and rate limiter), a cookie jar over https (the
/// session cookie is Secure), and the XSRF header echoed from the XSRF-TOKEN cookie, as the SPA does.
/// </summary>
internal sealed class AuthClient : IAsyncDisposable
{
    private static readonly Uri BaseAddress = new("https://localhost");

    private readonly WebApplicationFactory<Program> _factory;

    public AuthClient(PostgresFixture db, TimeProvider? clock = null, int rateLimitWindowSeconds = 60)
    {
        Logs = new CapturingLoggerProvider();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Testing")
            .UseSetting("ConnectionStrings:Scorecard", db.AppConnectionString)
            .UseSetting("ConnectionStrings:Identity", db.IdentityConnectionString)
            .UseSetting("AuthRateLimit:WindowSeconds", rateLimitWindowSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .ConfigureLogging(logging => logging.SetMinimumLevel(LogLevel.Trace).AddProvider(Logs))
            .ConfigureTestServices(services =>
            {
                if (clock is not null)
                {
                    services.AddSingleton(clock);
                }
            }));
        Http = NewBrowser();
    }

    public CookieContainer Cookies { get; } = new();

    public HttpClient Http { get; }

    public CapturingLoggerProvider Logs { get; }

    /// <summary>A second browser on the same Host: its own cookies, the same server state.</summary>
    public HttpClient NewBrowser(CookieContainer? cookies = null) =>
        _factory.CreateDefaultClient(BaseAddress, new CookieJar(cookies ?? Cookies));

    public Task<HttpResponseMessage> SignUpAsync(string email, string password = "parola-1234", string orgName = "Kurum", string displayName = "Ad Soyad") =>
        PostAsync("/api/auth/signup", new { displayName, orgName, email, password });

    public Task<HttpResponseMessage> LoginAsync(string email, string password = "parola-1234", bool rememberMe = false) =>
        PostAsync("/api/auth/login", new { email, password, rememberMe });

    public Task<HttpResponseMessage> LogoutAsync() => PostAsync("/api/auth/logout", new { });

    public Task<HttpResponseMessage> MeAsync() => Http.GetAsync("/api/auth/me", TestContext.Current.CancellationToken);

    public async Task<HttpResponseMessage> PostAsync(string path, object body, bool withXsrf = true)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        if (withXsrf)
        {
            // The token is tied to the session's user: fetch it fresh, as the SPA does after sign-in/out.
            (await Http.GetAsync("/api/auth/antiforgery", TestContext.Current.CancellationToken)).Dispose();
            request.Headers.Add("X-XSRF-TOKEN", Cookies.GetCookies(BaseAddress)["XSRF-TOKEN"]!.Value);
        }

        return await Http.SendAsync(request, TestContext.Current.CancellationToken);
    }

    public static async Task<(int Status, string? Title, string? Code)> ProblemAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var root = json.RootElement;
        return ((int)response.StatusCode,
            root.TryGetProperty("title", out var title) ? title.GetString() : null,
            root.TryGetProperty("code", out var code) ? code.GetString() : null);
    }

    public async ValueTask DisposeAsync()
    {
        Http.Dispose();
        await _factory.DisposeAsync();
    }

    private sealed class CookieJar(CookieContainer cookies) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var header = cookies.GetCookieHeader(request.RequestUri!);
            if (header.Length > 0)
            {
                request.Headers.Add("Cookie", header);
            }

            var response = await base.SendAsync(request, cancellationToken);
            if (response.Headers.TryGetValues("Set-Cookie", out var setCookies))
            {
                foreach (var setCookie in setCookies)
                {
                    cookies.SetCookies(request.RequestUri!, setCookie);
                }
            }

            return response;
        }
    }
}

/// <summary>Every log line the Host writes, all levels (spec 0002, AC-9 and AC-12).</summary>
internal sealed class CapturingLoggerProvider : ILoggerProvider
{
    public ConcurrentQueue<(LogLevel Level, string Category, string Message, Exception? Exception)> Entries { get; } = new();

    public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);

    public void Dispose()
    {
    }

    private sealed class Logger(CapturingLoggerProvider owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            owner.Entries.Enqueue((logLevel, category, formatter(state, exception), exception));
    }
}
