using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Scorecard.Organizations.Identity;

/// <summary>
/// The session's claims: the organization (the tenant of every request — spec 0002, R-7), the role and
/// the display name. Nothing here comes from the request.
/// </summary>
internal sealed class SessionClaimsFactory(UserManager<AppUser> users, IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<AppUser>(users, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(OrganizationsModule.OrgIdClaim, user.OrgId.ToString("D", System.Globalization.CultureInfo.InvariantCulture)));
        identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.ToString()));
        identity.AddClaim(new Claim(OrganizationsModule.DisplayNameClaim, user.DisplayName));
        return identity;
    }
}
