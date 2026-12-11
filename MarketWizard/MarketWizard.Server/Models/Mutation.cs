using HotChocolate;
using MarketWizard.Modules.Workspace.Application.Commands;
using MarketWizard.Server.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace MarketWizard.Server.Models;

public class Mutation
{
    public async Task<SessionResponse> Register(
        string? email,
        string? password,
        [Service] ISender sender,
        [Service] IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        var account = await GraphQlErrors.SendAsync(sender, new RegisterAccountCommand(email, password), cancellationToken);
        await AccountAuthentication.SignInAsync(GetHttpContext(httpContextAccessor), account);
        return new SessionResponse(true, account.Email);
    }

    public async Task<SessionResponse> Login(
        string? email,
        string? password,
        [Service] ISender sender,
        [Service] IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        var account = await GraphQlErrors.SendAsync(sender, new LoginAccountCommand(email, password), cancellationToken);
        await AccountAuthentication.SignInAsync(GetHttpContext(httpContextAccessor), account);
        return new SessionResponse(true, account.Email);
    }

    public async Task<bool> Logout([Service] IHttpContextAccessor httpContextAccessor)
    {
        await GetHttpContext(httpContextAccessor).SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return true;
    }

    public async Task<WatchlistResponse> CreateWatchlist(
        string? name,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var watchlist = await GraphQlErrors.SendAsync(sender, new CreateWatchlistCommand(userId, name), cancellationToken);
        return WatchlistResponse.From(watchlist);
    }

    public async Task<WatchlistResponse> UpdateWatchlist(
        Guid id,
        string? name,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var watchlist = await GraphQlErrors.SendAsync(sender, new UpdateWatchlistCommand(userId, id, name), cancellationToken);
        return WatchlistResponse.From(watchlist);
    }

    public async Task<bool> DeleteWatchlist(
        Guid id,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        return await GraphQlErrors.SendAsync(sender, new DeleteWatchlistCommand(userId, id), cancellationToken);
    }

    public async Task<WatchlistItemResponse> AddEtfToWatchlist(
        Guid watchlistId,
        string? theme,
        long isin,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var item = await GraphQlErrors.SendAsync(
            sender,
            new AddEtfToWatchlistCommand(userId, watchlistId, theme, isin),
            cancellationToken);
        return WatchlistItemResponse.From(item);
    }

    public async Task<WatchlistItemResponse> AddStockToWatchlist(
        Guid watchlistId,
        string? symbol,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var item = await GraphQlErrors.SendAsync(
            sender,
            new AddStockToWatchlistCommand(userId, watchlistId, symbol),
            cancellationToken);
        return WatchlistItemResponse.From(item);
    }

    public async Task<WatchlistItemResponse> AddLazyPortfolioToWatchlist(
        Guid watchlistId,
        int lazyPortfolioId,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var item = await GraphQlErrors.SendAsync(
            sender,
            new AddLazyPortfolioToWatchlistCommand(userId, watchlistId, lazyPortfolioId),
            cancellationToken);
        return WatchlistItemResponse.From(item);
    }

    public async Task<bool> RemoveWatchlistItem(
        Guid watchlistId,
        Guid itemId,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        return await GraphQlErrors.SendAsync(
            sender,
            new RemoveWatchlistItemCommand(userId, watchlistId, itemId),
            cancellationToken);
    }

    public async Task<PersonalPortfolioResponse> CreatePortfolio(
        string? name,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var portfolio = await GraphQlErrors.SendAsync(sender, new CreatePortfolioCommand(userId, name), cancellationToken);
        return PersonalPortfolioResponse.From(portfolio);
    }

    public async Task<PersonalPortfolioResponse> UpdatePortfolio(
        Guid id,
        string? name,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var portfolio = await GraphQlErrors.SendAsync(sender, new UpdatePortfolioCommand(userId, id, name), cancellationToken);
        return PersonalPortfolioResponse.From(portfolio);
    }

    public async Task<bool> DeletePortfolio(
        Guid id,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        return await GraphQlErrors.SendAsync(sender, new DeletePortfolioCommand(userId, id), cancellationToken);
    }

    public async Task<PortfolioEtfPurchaseResponse> AddEtfPurchase(
        Guid portfolioId,
        string? theme,
        long isin,
        decimal pricePerShare,
        decimal shares,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var purchase = await GraphQlErrors.SendAsync(
            sender,
            new AddEtfPurchaseCommand(userId, portfolioId, theme, isin, pricePerShare, shares),
            cancellationToken);
        return PortfolioEtfPurchaseResponse.From(purchase);
    }

    public async Task<bool> RemovePortfolioPurchase(
        Guid portfolioId,
        Guid purchaseId,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        return await GraphQlErrors.SendAsync(
            sender,
            new RemovePortfolioPurchaseCommand(userId, portfolioId, purchaseId),
            cancellationToken);
    }

    private static HttpContext GetHttpContext(IHttpContextAccessor accessor) =>
        accessor.HttpContext ?? throw GraphQlErrors.Create("The request context is unavailable.", "INTERNAL_ERROR");
}