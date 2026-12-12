using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Scorecard.Organizations.Identity;

/// <summary>
/// Lets <c>dotnet ef</c> build the identity context. Migrations run as the table owner (ADR 0002, 0004):
/// SCORECARD_OWNER_CONNECTION, else the local compose.yaml database. Apply after the Organizations migrations.
/// </summary>
internal sealed class IdentityDesignTimeFactory : IDesignTimeDbContextFactory<IdentityStoreDbContext>
{
    private const string LocalOwnerConnection =
        "Host=localhost;Port=5432;Database=scorecard;Username=scorecard_owner;Password=scorecard_owner_dev";

    public IdentityStoreDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("SCORECARD_OWNER_CONNECTION") ?? LocalOwnerConnection;
        var options = new DbContextOptionsBuilder<IdentityStoreDbContext>()
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", IdentityStoreDbContext.Schema))
            .Options;
        return new IdentityStoreDbContext(options);
    }
}
