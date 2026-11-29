using System.ComponentModel.DataAnnotations;
using HotChocolate;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Server.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MarketWizard.Server.Models;

public class Mutation
{
    public async Task<SessionResponse> Register(
        string? email,
        string? password,
        [Service] MarketWizardContext db,
        [Service] IPasswordHasher<UserAccount> passwordHasher,
        [Service] IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        email = email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !new EmailAddressAttribute().IsValid(email))
            throw GraphQlErrors.Create("Enter a valid email address.", "BAD_USER_INPUT");
        if (string.IsNullOrEmpty(password) || password.Length < 12)
            throw GraphQlErrors.Create("Password must be at least 12 characters.", "BAD_USER_INPUT");

        var normalizedEmail = email.ToUpperInvariant();
        if (await db.UserAccounts.AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken))
            throw GraphQlErrors.Create("An account with this email already exists.", "ACCOUNT_EXISTS");

        var user = new UserAccount { Email = email, NormalizedEmail = normalizedEmail };
        user.PasswordHash = passwordHasher.HashPassword(user, password);
        db.UserAccounts.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_UserAccounts_NormalizedEmail"
        })
        {
            throw GraphQlErrors.Create("An account with this email already exists.", "ACCOUNT_EXISTS");
        }

        await AccountAuthentication.SignInAsync(GetHttpContext(httpContextAccessor), user);
        return new SessionResponse(true, user.Email);
    }

    public async Task<SessionResponse> Login(
        string? email,
        string? password,
        [Service] MarketWizardContext db,
        [Service] IPasswordHasher<UserAccount> passwordHasher,
        [Service] IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            throw GraphQlErrors.Create("Invalid email or password.", "UNAUTHENTICATED");

        var normalizedEmail = email.Trim().ToUpperInvariant();
        var user = await db.UserAccounts.SingleOrDefaultAsync(
            account => account.NormalizedEmail == normalizedEmail,
            cancellationToken);
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            throw GraphQlErrors.Create("Invalid email or password.", "UNAUTHENTICATED");

        await AccountAuthentication.SignInAsync(GetHttpContext(httpContextAccessor), user);
        return new SessionResponse(true, user.Email);
    }

    public async Task<bool> Logout([Service] IHttpContextAccessor httpContextAccessor)
    {
        await GetHttpContext(httpContextAccessor).SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return true;
    }

    public async Task<WatchlistResponse> CreateWatchlist(
        string? name,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] MarketWizardContext db,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        name = NormalizeWatchlistName(name);
        var watchlist = new Watchlist { UserId = userId, Name = name };
        db.Watchlists.Add(watchlist);
        await db.SaveChangesAsync(cancellationToken);
        return WatchlistResponse.From(watchlist);
    }

    public async Task<WatchlistResponse> UpdateWatchlist(
        Guid id,
        string? name,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] MarketWizardContext db,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        name = NormalizeWatchlistName(name);
        var watchlist = await db.Watchlists.Include(item => item.Items)
            .ThenInclude(item => item.EtfFund)
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);
        if (watchlist is null)
            throw GraphQlErrors.Create("The watchlist was not found.", "NOT_FOUND");

        watchlist.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return WatchlistResponse.From(watchlist);
    }

    public async Task<bool> DeleteWatchlist(
        Guid id,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] MarketWizardContext db,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(
            item => item.Id == id && item.UserId == userId,
            cancellationToken);
        if (watchlist is null)
            throw GraphQlErrors.Create("The watchlist was not found.", "NOT_FOUND");

        db.Watchlists.Remove(watchlist);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<WatchlistItemResponse> AddEtfToWatchlist(
        Guid watchlistId,
        string? theme,
        long isin,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] MarketWizardContext db,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(
            item => item.Id == watchlistId && item.UserId == userId,
            cancellationToken);
        if (watchlist is null)
            throw GraphQlErrors.Create("The watchlist was not found.", "NOT_FOUND");
        if (isin <= 0 || string.IsNullOrWhiteSpace(theme))
            throw GraphQlErrors.Create("A valid ETF theme and ISIN are required.", "BAD_USER_INPUT");

        var fund = await db.EtfFunds.AsNoTracking()
            .Where(item => item.Isin == isin && item.EtfTheme.Theme == theme)
            .Select(item => new { item.EtfThemeId, item.Isin, item.Name })
            .SingleOrDefaultAsync(cancellationToken);
        if (fund is null)
            throw GraphQlErrors.Create("The ETF was not found in this theme.", "NOT_FOUND");

        var duplicate = await db.WatchlistItems.AnyAsync(
            item => item.WatchlistId == watchlist.Id && item.EtfThemeId == fund.EtfThemeId && item.Isin == fund.Isin,
            cancellationToken);
        if (duplicate)
            throw GraphQlErrors.Create("This ETF is already in the watchlist.", "ALREADY_EXISTS");

        var item = new WatchlistItem
        {
            WatchlistId = watchlist.Id,
            EtfThemeId = fund.EtfThemeId,
            Isin = fund.Isin
        };
        db.WatchlistItems.Add(item);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_WatchlistItems_WatchlistId_EtfThemeId_Isin"
        })
        {
            throw GraphQlErrors.Create("This ETF is already in the watchlist.", "ALREADY_EXISTS");
        }

        return new WatchlistItemResponse(item.Id, fund.Isin, fund.Name, fund.EtfThemeId);
    }

    public async Task<bool> RemoveWatchlistItem(
        Guid watchlistId,
        Guid itemId,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] MarketWizardContext db,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var item = await db.WatchlistItems.SingleOrDefaultAsync(
            value => value.Id == itemId && value.WatchlistId == watchlistId && value.Watchlist.UserId == userId,
            cancellationToken);
        if (item is null)
            throw GraphQlErrors.Create("The watchlist item was not found.", "NOT_FOUND");

        db.WatchlistItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string NormalizeWatchlistName(string? name)
    {
        name = name?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            throw GraphQlErrors.Create("Watchlist name must contain 1 to 100 characters.", "BAD_USER_INPUT");
        return name;
    }

    private static HttpContext GetHttpContext(IHttpContextAccessor accessor) =>
        accessor.HttpContext ?? throw GraphQlErrors.Create("The request context is unavailable.", "INTERNAL_ERROR");
}