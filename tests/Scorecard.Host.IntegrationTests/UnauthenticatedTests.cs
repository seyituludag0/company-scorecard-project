using System.Net;
using Microsoft.Extensions.Logging;

namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0002, AC-9 — closes backlog B-10 (401, not 500).</summary>
[Trait("Category", "Integration")]
public sealed class UnauthenticatedTests(PostgresFixture db)
{
    [Theory]
    [InlineData("/api/auth/me")]
    [InlineData("/api/organizations/0198c0de-0000-7000-8000-000000000000")]
    [InlineData("/api/yok-boyle-bir-yol")]
    public async Task AC9_protected_and_unknown_api_paths_answer_401_without_details(string path)
    {
        await using var client = new AuthClient(db);

        using var response = await client.Http.GetAsync(path, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain("Exception", body, StringComparison.Ordinal);
        Assert.DoesNotContain("   at ", body, StringComparison.Ordinal);
        Assert.DoesNotContain(client.Logs.Entries, e => e.Level >= LogLevel.Error || e.Exception is not null);
    }

    [Fact]
    public async Task AC9_unknown_api_path_is_404_with_a_session()
    {
        await using var client = new AuthClient(db);
        (await client.SignUpAsync($"yol.{Guid.NewGuid():N}@boreas.com.tr")).Dispose();

        using var response = await client.Http.GetAsync("/api/yok-boyle-bir-yol", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AC9_health_stays_anonymous()
    {
        await using var client = new AuthClient(db);

        using var response = await client.Http.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
