using System.Net.Mail;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Scorecard.Organizations.Identity;

/// <summary>Spec 0002: sign-up, sign-in, sign-out, the session's user, the antiforgery token.</summary>
internal static class AuthEndpoints
{
    public const string RateLimitPolicy = "auth";

    private const int MaxNameLength = 200;
    private const int MinPasswordLength = 10;
    private const int MaxPasswordLength = 128;
    private static readonly TimeSpan RememberMeLifetime = TimeSpan.FromDays(14);

    public static void Map(IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/auth");

        auth.MapGet("/antiforgery", IssueAntiforgeryToken).AllowAnonymous();
        auth.MapPost("/signup", SignUpAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicy).AddEndpointFilter(ValidateAntiforgery);
        auth.MapPost("/login", SignInAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicy).AddEndpointFilter(ValidateAntiforgery);
        auth.MapPost("/logout", SignOutAsync).RequireAuthorization().AddEndpointFilter(ValidateAntiforgery);
        auth.MapGet("/me", CurrentUserAsync).RequireAuthorization();
    }

    private static IResult IssueAntiforgeryToken(HttpContext context, IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(context);
        context.Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!, new CookieOptions
        {
            HttpOnly = false, // the SPA reads it and echoes it in the X-XSRF-TOKEN header
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
        });
        return Results.NoContent();
    }

    private static async ValueTask<object?> ValidateAntiforgery(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var antiforgery = context.HttpContext.RequestServices.GetRequiredService<IAntiforgery>();
        try
        {
            await antiforgery.ValidateRequestAsync(context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Geçersiz istek.", extensions: Code("auth.antiforgery"));
        }

        return await next(context);
    }

    private static async Task<IResult> SignUpAsync(
        SignupBody body, SignupService signup, SignInManager<AppUser> signIn, HttpContext context, CancellationToken cancellationToken)
    {
        var errors = Validate(body);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var result = await signup.SignUpAsync(
            new SignupRequest(body.DisplayName!, body.OrgName!.Trim(), body.Email!, body.Password!), cancellationToken);
        if (result.IsEmailUnavailable)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["email"] = ["Bu e-posta ile kayıt yapılamıyor."] });
        }

        if (result.User is not { } user)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["password"] = ["Parola kabul edilmedi."] });
        }

        await signIn.SignInAsync(user, isPersistent: false);
        return Results.Created("/api/auth/me", null);
    }

    private static async Task<IResult> SignInAsync(
        LoginBody body, UserManager<AppUser> users, SignInManager<AppUser> signIn, UnknownAccountLockout unknownLockout, TimeProvider clock)
    {
        var email = body.Email ?? string.Empty;
        if (email.Trim().Length > AppUser.MaxEmailLength)
        {
            // No account can have it (review round 1, M-1): refused before any lookup or lock bookkeeping.
            return InvalidCredentials();
        }

        var normalized = AppUser.NormalizeEmail(email);
        var user = string.IsNullOrWhiteSpace(email) ? null : await users.FindByEmailAsync(email);

        if (user is null)
        {
            // AC-4/AC-5: an unknown e-mail answers exactly like a wrong password, and locks alike.
            if (unknownLockout.IsLocked(normalized))
            {
                return Locked();
            }

            unknownLockout.RecordFailure(normalized);
            return unknownLockout.IsLocked(normalized) ? Locked() : InvalidCredentials();
        }

        var check = await signIn.CheckPasswordSignInAsync(user, body.Password ?? string.Empty, lockoutOnFailure: true);
        if (check.IsLockedOut)
        {
            return Locked();
        }

        if (!check.Succeeded)
        {
            return InvalidCredentials();
        }

        var properties = body.RememberMe
            ? new AuthenticationProperties { IsPersistent = true, ExpiresUtc = clock.GetUtcNow() + RememberMeLifetime, AllowRefresh = false }
            : new AuthenticationProperties { IsPersistent = false };
        await signIn.SignInAsync(user, properties);
        return Results.NoContent();
    }

    private static async Task<IResult> SignOutAsync(ClaimsPrincipal principal, UserManager<AppUser> users, SignInManager<AppUser> signIn)
    {
        // Plan 0002, R-3: a new security stamp invalidates every cookie of this user, on every device.
        if (await users.GetUserAsync(principal) is { } user)
        {
            await users.UpdateSecurityStampAsync(user);
        }

        await signIn.SignOutAsync();
        return Results.NoContent();
    }

    private static async Task<IResult> CurrentUserAsync(ClaimsPrincipal principal, OrganizationsDbContext organizations, CancellationToken cancellationToken)
    {
        var orgName = await organizations.Organizations.Select(o => o.Name).SingleOrDefaultAsync(cancellationToken);
        return Results.Ok(new CurrentUser(
            principal.FindFirstValue(OrganizationsModule.DisplayNameClaim) ?? string.Empty,
            principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
            orgName ?? string.Empty));
    }

    private static Dictionary<string, string[]> Validate(SignupBody body)
    {
        var errors = new Dictionary<string, string[]>();
        Required("displayName", body.DisplayName, "Ad soyad zorunludur.", "Ad soyad en fazla 200 karakter olabilir.");
        Required("orgName", body.OrgName, "Kurum adı zorunludur.", "Kurum adı en fazla 200 karakter olabilir.");

        var email = body.Email?.Trim();
        if (string.IsNullOrEmpty(email))
        {
            errors["email"] = ["E-posta zorunludur."];
        }
        else if (email.Length > AppUser.MaxEmailLength)
        {
            errors["email"] = ["E-posta en fazla 256 karakter olabilir."];
        }
        else if (!MailAddress.TryCreate(email, out var parsed) || !string.Equals(parsed.Address, email, StringComparison.Ordinal) || !email.Contains('.', StringComparison.Ordinal))
        {
            errors["email"] = ["Geçerli bir e-posta adresi girin."];
        }

        var password = body.Password ?? string.Empty;
        if (password.Length < MinPasswordLength)
        {
            errors["password"] = ["Parola en az 10 karakter olmalıdır."];
        }
        else if (password.Length > MaxPasswordLength)
        {
            errors["password"] = ["Parola en fazla 128 karakter olabilir."];
        }

        return errors;

        void Required(string field, string? value, string missing, string tooLong)
        {
            var trimmed = value?.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                errors[field] = [missing];
            }
            else if (trimmed.Length > MaxNameLength)
            {
                errors[field] = [tooLong];
            }
        }
    }

    private static IResult InvalidCredentials() =>
        Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "E-posta veya parola hatalı.", extensions: Code("auth.invalid_credentials"));

    private static IResult Locked() =>
        Results.Problem(statusCode: StatusCodes.Status423Locked, title: "Çok fazla başarısız deneme.", extensions: Code("auth.locked"));

    private static Dictionary<string, object?> Code(string code) => new() { ["code"] = code };

    private sealed record SignupBody(string? DisplayName, string? OrgName, string? Email, string? Password);

    private sealed record LoginBody(string? Email, string? Password, bool RememberMe);

    private sealed record CurrentUser(string DisplayName, string Email, string Role, string OrgName);
}
