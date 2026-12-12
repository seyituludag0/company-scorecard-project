using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Scorecard.Organizations;

/// <summary>Reading an organization record. Another tenant's organization is 404, never 403 (docs/security.md).</summary>
internal static class OrganizationEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/organizations/{id:guid}", async (Guid id, OrganizationsDbContext organizations, CancellationToken cancellationToken) =>
            await organizations.Organizations.Where(o => o.Id == id).Select(o => new { o.Id, o.Name }).SingleOrDefaultAsync(cancellationToken)
                is { } organization
                ? Results.Ok(organization)
                : Results.NotFound())
            .RequireAuthorization();
    }
}
