using Microsoft.AspNetCore.Identity;
using Scorecard.Organizations.Contracts;

namespace Scorecard.Organizations.Identity;

/// <summary>
/// A user of one organization (spec 0002, R-2: one organization per user; e-mail unique system-wide).
/// Stored in the identity schema, reachable only by the scorecard_identity role (ADR 0004).
/// </summary>
internal sealed class AppUser : IdentityUser<Guid>
{
    public Guid OrgId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    /// <summary>Identity's Email/UserName columns are varchar(256) (docs/conventions.md, Known traps).</summary>
    public const int MaxEmailLength = 256;

    /// <summary>
    /// Trimmed and upper-cased with the invariant culture: under tr-TR, "i".ToUpper() would be "İ"
    /// (docs/conventions.md, Known traps).
    /// </summary>
    public static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();
}
