using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Scorecard.Organizations.Contracts;
using Scorecard.Organizations.Domain;
using Scorecard.Shared.Kernel;

namespace Scorecard.Organizations.Identity;

/// <summary>
/// Spec 0002, AC-1: the organization and its Owner are created in one transaction on one
/// scorecard_identity connection — the organization row under its own RLS policy (ADR 0004). The
/// connection lives as long as the request's scope: signing in right after sign-up uses the same contexts.
/// </summary>
internal sealed class SignupService(
    OrganizationsDbContext organizations,
    IdentityStoreDbContext identity,
    UserManager<AppUser> users,
    TenantContext tenant,
    TimeProvider clock,
    IdentityConnection identityConnection) : IAsyncDisposable
{
    private NpgsqlConnection? _connection;

    public async Task<SignupResult> SignUpAsync(SignupRequest request, CancellationToken cancellationToken)
    {
        var orgId = Guid.CreateVersion7(clock.GetUtcNow());
        tenant.Set(orgId);

        _connection = new NpgsqlConnection(identityConnection.Value);
        organizations.Database.SetDbConnection(_connection);
        identity.Database.SetDbConnection(_connection);

        // Opening through the organizations context runs the tenant interceptor: app.org_id = orgId.
        await organizations.Database.OpenConnectionAsync(cancellationToken);
        await using var transaction = await organizations.Database.BeginTransactionAsync(cancellationToken);
        await identity.Database.UseTransactionAsync(transaction.GetDbTransaction(), cancellationToken);
        try
        {
            return await CreateAsync(request, orgId, transaction, cancellationToken);
        }
        finally
        {
            // The identity context joined a transaction it does not own: release it on every path, so signing
            // in right after sign-up runs on the same connection without it.
            await identity.Database.UseTransactionAsync(null, CancellationToken.None);
        }
    }

    private async Task<SignupResult> CreateAsync(
        SignupRequest request, Guid orgId, IDbContextTransaction transaction, CancellationToken cancellationToken)
    {

        organizations.Organizations.Add(new Organization(orgId, request.OrgName, clock.GetUtcNow()));
        await organizations.SaveChangesAsync(cancellationToken);

        var email = request.Email.Trim();
        var user = new AppUser
        {
            Id = Guid.CreateVersion7(clock.GetUtcNow()),
            UserName = email,
            Email = email,
            OrgId = orgId,
            DisplayName = request.DisplayName.Trim(),
            Role = UserRole.Owner,
        };

        IdentityResult created;
        try
        {
            created = await users.CreateAsync(user, request.Password);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // A concurrent sign-up with the same e-mail won the race (AC-3).
            return SignupResult.EmailUnavailable;
        }

        if (!created.Succeeded)
        {
            return created.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName))
                ? SignupResult.EmailUnavailable
                : SignupResult.Rejected;
        }

        await transaction.CommitAsync(cancellationToken);
        return SignupResult.Created(user);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }
    }
}

internal sealed record SignupRequest(string DisplayName, string OrgName, string Email, string Password);

internal sealed record SignupResult(AppUser? User, bool IsEmailUnavailable)
{
    public static readonly SignupResult EmailUnavailable = new(null, true);

    public static readonly SignupResult Rejected = new(null, false);

    public static SignupResult Created(AppUser user) => new(user, false);
}

/// <summary>The scorecard_identity connection string (ADR 0004).</summary>
internal sealed record IdentityConnection(string Value);
