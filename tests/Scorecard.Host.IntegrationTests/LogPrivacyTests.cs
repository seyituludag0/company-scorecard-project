namespace Scorecard.Host.IntegrationTests;

/// <summary>Spec 0002, AC-12 — sensitive area: personal data (KVKK).</summary>
[Trait("Category", "Integration")]
public sealed class LogPrivacyTests(PostgresFixture db)
{
    [Fact]
    public async Task AC12_no_email_or_password_in_logs()
    {
        await using var client = new AuthClient(db);
        var local = $"gizli.{Guid.NewGuid():N}";
        var email = $"{local}@boreas.com.tr";
        const string password = "cok-gizli-parola-42";
        const string wrongPassword = "yanlis-gizli-parola-7";

        (await client.SignUpAsync(email, password)).Dispose();
        (await client.SignUpAsync(email, password)).Dispose(); // duplicate e-mail path
        (await client.LogoutAsync()).Dispose();
        for (var i = 0; i < 6; i++)
        {
            (await client.LoginAsync(email, wrongPassword)).Dispose(); // failures and the lock
        }

        (await client.LoginAsync($"yok.{local}@boreas.com.tr", wrongPassword)).Dispose();

        Assert.NotEmpty(client.Logs.Entries);
        foreach (var entry in client.Logs.Entries)
        {
            var text = entry.Message + entry.Exception;
            Assert.DoesNotContain(local, text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(password, text, StringComparison.Ordinal);
            Assert.DoesNotContain(wrongPassword, text, StringComparison.Ordinal);
        }
    }
}
