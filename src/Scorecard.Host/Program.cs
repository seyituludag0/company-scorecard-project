using Microsoft.AspNetCore.Authorization;
using Scorecard.Organizations;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Scorecard")
    ?? throw new InvalidOperationException("Connection string 'Scorecard' (application role) is not configured.");

builder.Services.AddOrganizations(connectionString);
builder.Services.AddProblemDetails();

// docs/security.md: default deny — an endpoint without its own policy requires an authenticated user.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthorization();

// Spec 0001, R-1: liveness + database readiness, anonymous, body is only "Healthy" or "Unhealthy".
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();

public partial class Program;
