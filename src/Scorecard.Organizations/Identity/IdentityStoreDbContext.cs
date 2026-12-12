using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Scorecard.Organizations.Identity;

/// <summary>
/// Users, outside tenant RLS: sign-in must find a user before its organization is known. The identity
/// schema is reachable only by the scorecard_identity role, never by scorecard_app (ADR 0004).
/// </summary>
internal sealed class IdentityStoreDbContext(DbContextOptions<IdentityStoreDbContext> options)
    : IdentityUserContext<AppUser, Guid>(options)
{
    public const string Schema = "identity";

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema(Schema);

        builder.Entity<AppUser>(user =>
        {
            user.Property(u => u.DisplayName).HasMaxLength(200).IsRequired();
            user.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            user.Property(u => u.OrgId).IsRequired();
            user.HasIndex(u => u.OrgId);

            // R-2: one account per e-mail, system-wide; the database decides a concurrent sign-up race (AC-3).
            user.HasIndex(u => u.NormalizedEmail).HasDatabaseName("UX_users_normalized_email").IsUnique();
        });
    }
}
