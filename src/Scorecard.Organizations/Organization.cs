namespace Scorecard.Organizations.Domain;

/// <summary>Kurum — the tenant. Its id is the tenant key every other tenant-owned table carries as org_id.</summary>
internal sealed class Organization
{
    public Organization(Guid id, string name, DateTimeOffset createdAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Organization id must not be empty.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Id = id;
        Name = name.Trim();
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
}
