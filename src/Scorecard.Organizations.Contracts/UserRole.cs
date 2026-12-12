namespace Scorecard.Organizations.Contracts;

/// <summary>A user's role in their organization (docs/domain.md; matrix in docs/security.md).</summary>
public enum UserRole
{
    Owner,
    Sales,
    Finance,
    Viewer,
}
