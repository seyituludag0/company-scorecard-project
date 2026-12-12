namespace Scorecard.Organizations.Contracts;

/// <summary>Identifies a tenant (Kurum). The public handle other modules use for an organization.</summary>
public readonly record struct OrganizationId(Guid Value);
