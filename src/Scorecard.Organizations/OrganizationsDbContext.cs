using Microsoft.EntityFrameworkCore;
using Scorecard.Organizations.Domain;
using Scorecard.Shared.Kernel;

namespace Scorecard.Organizations;

/// <summary>
/// The Organizations module's own storage. Tenant isolation, layer 1: a global query filter on the
/// tenant; layer 2 is PostgreSQL Row-Level Security (ADR 0002, migration 0001).
/// </summary>
internal sealed class OrganizationsDbContext(DbContextOptions<OrganizationsDbContext> options, TenantContext tenant)
    : DbContext(options)
{
    public DbSet<Organization> Organizations => Set<Organization>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Organization>(entity =>
        {
            entity.ToTable("organizations");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(o => o.Name).HasColumnName("name").IsRequired();
            entity.Property(o => o.CreatedAt).HasColumnName("created_at");
            entity.HasQueryFilter(o => o.Id == tenant.OrganizationId);
        });
    }
}
