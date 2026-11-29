using HotChocolate;
using MarketWizard.Application.Commands;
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

    private static HttpContext GetHttpContext(IHttpContextAccessor accessor) =>
        accessor.HttpContext ?? throw GraphQlErrors.Create("The request context is unavailable.", "INTERNAL_ERROR");
}