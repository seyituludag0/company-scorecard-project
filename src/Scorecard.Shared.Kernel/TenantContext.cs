namespace Scorecard.Shared.Kernel;

/// <summary>
/// The tenant (Kurum) of the current unit of work. Set only from the authenticated session
/// (docs/security.md); never from a URL or request body. Empty means "no tenant": nothing is visible.
/// </summary>
public sealed class TenantContext
{
    public Guid? OrganizationId { get; private set; }

    public void Set(Guid organizationId)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization id must not be empty.", nameof(organizationId));
        }

        OrganizationId = organizationId;
    }
}
