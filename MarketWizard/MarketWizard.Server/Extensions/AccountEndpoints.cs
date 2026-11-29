using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MarketWizard.Server.Extensions;

public static class AccountEndpoints
{
    public static IServiceCollection AddAccountAuthentication(
        this IServiceCollection services,
        IWebHostEnvironment environment)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "MarketWizard.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = environment.IsDevelopment()
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;
                options.ExpireTimeSpan = TimeSpan.FromDays(14);
                options.SlidingExpiration = true;
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });
        services.AddAuthorization();
        services.AddScoped<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
        return services;
    }

    public static void MapAccountEndpoints(this RouteGroupBuilder api)
    {
        var auth = api.MapGroup("auth");

        auth.MapGet("me", (ClaimsPrincipal principal) =>
        {
            var email = principal.Identity?.IsAuthenticated == true ? principal.Identity.Name : null;
            return Results.Ok(new SessionResponse(email is not null, email));
        }).AllowAnonymous();

        auth.MapPost("register", async Task<IResult> (
            RegisterRequest request,
            MarketWizardContext db,
            IPasswordHasher<UserAccount> passwordHasher,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            var email = request.Email?.Trim();
            if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !new EmailAddressAttribute().IsValid(email))
                return Results.BadRequest(new { error = "Enter a valid email address." });
            if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 12)
                return Results.BadRequest(new { error = "Password must be at least 12 characters." });

            var normalizedEmail = email.ToUpperInvariant();
            if (await db.UserAccounts.AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken))
                return Results.Conflict(new { error = "An account with this email already exists." });

            var user = new UserAccount { Email = email, NormalizedEmail = normalizedEmail };
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
            db.UserAccounts.Add(user);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: "IX_UserAccounts_NormalizedEmail"
                })
            {
                return Results.Conflict(new { error = "An account with this email already exists." });
            }

            await SignInAsync(httpContext, user);
            return Results.Created("/api/auth/me", new SessionResponse(true, user.Email));
        }).AllowAnonymous();

        auth.MapPost("login", async Task<IResult> (
            LoginRequest request,
            MarketWizardContext db,
            IPasswordHasher<UserAccount> passwordHasher,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
                return Results.Unauthorized();

            var normalizedEmail = request.Email.Trim().ToUpperInvariant();
            var user = await db.UserAccounts.SingleOrDefaultAsync(
                account => account.NormalizedEmail == normalizedEmail,
                cancellationToken);
            if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                return Results.Unauthorized();

            await SignInAsync(httpContext, user);
            return Results.Ok(new SessionResponse(true, user.Email));
        }).AllowAnonymous();

        auth.MapPost("logout", async (HttpContext httpContext) =>
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.NoContent();
        }).AllowAnonymous();
    }

    private static Task SignInAsync(HttpContext httpContext, UserAccount user)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Email, user.Email)
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        return httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
            });
    }

    public sealed record RegisterRequest(string? Email, string? Password);
    public sealed record LoginRequest(string? Email, string? Password);
    public sealed record SessionResponse(bool Authenticated, string? Email);
}