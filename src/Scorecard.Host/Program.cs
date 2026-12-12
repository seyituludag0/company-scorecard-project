using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Scorecard.Host;
using Scorecard.Organizations;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Scorecard")
    ?? throw new InvalidOperationException("Connection string 'Scorecard' (application role) is not configured.");
var identityConnectionString = builder.Configuration.GetConnectionString("Identity")
    ?? throw new InvalidOperationException("Connection string 'Identity' (scorecard_identity role) is not configured.");

builder.Services.AddOrganizations(connectionString, identityConnectionString);
builder.Services.AddProblemDetails();

// Spec 0002, AC-7/AC-9: the session cookie; unauthenticated → 401 and forbidden → 403, never a redirect.
// Identity's own cookie set: its security-stamp check signs out of the companion schemes when it rejects a session.
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options =>
    {
        options.Cookie.Name = "scorecard.session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            },
            OnValidatePrincipal = async context =>
            {
                await SecurityStampValidator.ValidatePrincipalAsync(context);

                // A verified stamp renews the cookie, and a renewal restarts its lifetime. Remember-me sessions
                // must not slide: their 14 days are absolute (spec 0002, AC-7).
                if (context.Properties.AllowRefresh == false)
                {
                    context.ShouldRenew = false;
                }
            },
        };
    });

// Plan 0002, R-3: the security stamp is checked on every request, so sign-out invalidates old cookies at once.
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
    options.Cookie.Name = "scorecard.antiforgery";
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Spec 0002, AC-6: at most 10 sign-up/sign-in attempts per minute per client IP.
var authWindow = builder.Configuration.GetValue("AuthRateLimit:WindowSeconds", 60);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        var problems = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        await problems.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context.HttpContext,
            ProblemDetails = { Status = StatusCodes.Status429TooManyRequests, Title = "Çok fazla deneme.", Extensions = { ["code"] = "auth.rate_limited" } },
        });
    };
    options.AddPolicy(OrganizationsModule.AuthRateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromSeconds(authWindow), QueueLimit = 0 }));
});

// docs/security.md: default deny — an endpoint without its own policy requires an authenticated user.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// The SPA is served from the same origin as the API (spec 0002; plan 0001, R-7): `dotnet publish` copies web/dist.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<TenantFromSessionMiddleware>();
app.UseAuthorization();

// Spec 0001, R-1: liveness + database readiness, anonymous, body is only "Healthy" or "Unhealthy".
app.MapHealthChecks("/health").AllowAnonymous();
app.MapOrganizations();

// Spec 0002, AC-9: an unknown API path is 401 without a session (fallback policy) and 404 with one.
app.MapFallback("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();

public partial class Program;
