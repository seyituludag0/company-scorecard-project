using System.Globalization;
using Scorecard.Organizations;
using Scorecard.Shared.Kernel;

namespace Scorecard.Host;

/// <summary>
/// Spec 0002, R-7: the tenant of a request is the signed-in user's organization, from the session only —
/// never from the URL, query or body (docs/security.md). No session: no tenant, and RLS shows nothing.
/// </summary>
internal sealed class TenantFromSessionMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context, TenantContext tenant)
    {
        if (context.User.Identity?.IsAuthenticated == true
            && Guid.TryParseExact(context.User.FindFirst(OrganizationsModule.OrgIdClaim)?.Value, "D", out var orgId))
        {
            tenant.Set(orgId);
        }

        return next(context);
    }
}
