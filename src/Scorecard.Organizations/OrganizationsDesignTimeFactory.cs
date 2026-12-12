using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Scorecard.Shared.Kernel;

namespace Scorecard.Organizations;

/// <summary>
/// Lets <c>dotnet ef</c> build the context without the Host. Migrations run as the table owner
/// (ADR 0002): SCORECARD_OWNER_CONNECTION, else the local compose.yaml database.
/// </summary>
internal sealed class OrganizationsDesignTimeFactory : IDesignTimeDbContextFactory<OrganizationsDbContext>
{
    private const string LocalOwnerConnection =
        "Host=localhost;Port=5432;Database=scorecard;Username=scorecard_owner;Password=scorecard_owner_dev";

    public OrganizationsDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("SCORECARD_OWNER_CONNECTION") ?? LocalOwnerConnection;
        var options = new DbContextOptionsBuilder<OrganizationsDbContext>().UseNpgsql(connectionString).Options;
        return new OrganizationsDbContext(options, new TenantContext());
    }
}
