using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0001, R-1: liveness + database readiness, anonymous, no internal details.</summary>
[Trait("Category", "Integration")]
public sealed class HealthEndpointTests(PostgresFixture db)
{
    [Fact]
    public async Task AC1_healthy_when_database_reachable()
    {
        var (status, body) = await GetHealthAsync(db.AppConnectionString);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("Healthy", body);
    }

    [Fact]
    public async Task AC2_unhealthy_when_database_unreachable()
    {
        var (status, body) = await GetHealthAsync(ConnectionTo(ClosedPort()));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("Unhealthy", body);
    }

    [Fact]
    public async Task AC2_unhealthy_when_database_does_not_answer_within_2s()
    {
        await using var hanging = new HangingTcpServer();
        var clock = Stopwatch.StartNew();

        var (status, body) = await GetHealthAsync(ConnectionTo(hanging.Port));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("Unhealthy", body);
        Assert.InRange(clock.Elapsed, TimeSpan.FromSeconds(1.5), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task AC2_responses_carry_no_internal_details()
    {
        foreach (var connectionString in new[] { db.AppConnectionString, ConnectionTo(ClosedPort()) })
        {
            using var factory = CreateFactory(connectionString);
            using var response = await factory.CreateClient().GetAsync("/health", TestContext.Current.CancellationToken);
            var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            Assert.Contains(body, new[] { "Healthy", "Unhealthy" });
            Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
            Assert.DoesNotContain(response.Headers, h => h.Key is "Server" or "X-Powered-By" or "X-AspNet-Version");
        }
    }

    private static async Task<(HttpStatusCode Status, string Body)> GetHealthAsync(string connectionString)
    {
        using var factory = CreateFactory(connectionString);
        using var response = await factory.CreateClient().GetAsync("/health", TestContext.Current.CancellationToken);
        return (response.StatusCode, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    private static WebApplicationFactory<Program> CreateFactory(string connectionString) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Testing")
            .UseSetting("ConnectionStrings:Scorecard", connectionString)
            .UseSetting("ConnectionStrings:Identity", connectionString));

    private static string ConnectionTo(int port) =>
        $"Host=127.0.0.1;Port={port};Database=scorecard;Username=scorecard_app;Password=x;Timeout=15;Pooling=false";

    private static int ClosedPort()
    {
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        return port;
    }
}
