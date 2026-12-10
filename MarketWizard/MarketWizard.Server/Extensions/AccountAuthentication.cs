using System.Security.Claims;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace MarketWizard.Server.Extensions;

public static class AccountAuthentication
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
        services.AddHttpContextAccessor();
        services.AddScoped<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
        services.AddScoped<IAccountPasswordHasher, IdentityAccountPasswordHasher>();
        return services;
    }

    internal static Task SignInAsync(HttpContext httpContext, AccountDto account)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new Claim(ClaimTypes.Name, account.Email),
            new Claim(ClaimTypes.Email, account.Email)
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

}

internal sealed class IdentityAccountPasswordHasher(IPasswordHasher<UserAccount> passwordHasher) : IAccountPasswordHasher
{
    public string Hash(string email, string password) =>
        passwordHasher.HashPassword(CreateAccount(email), password);

    public bool Verify(string email, string passwordHash, string password) =>
        passwordHasher.VerifyHashedPassword(CreateAccount(email), passwordHash, password) != PasswordVerificationResult.Failed;

    private static UserAccount CreateAccount(string email) => new()
    {
        Email = email,
        NormalizedEmail = email.ToUpperInvariant()
    };
}