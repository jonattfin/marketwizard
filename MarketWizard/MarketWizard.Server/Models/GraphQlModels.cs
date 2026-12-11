using System.Security.Claims;
using MarketWizard.Contracts.Models;
using HotChocolate;
using MarketWizard.Contracts.Exceptions;
using MediatR;

namespace MarketWizard.Server.Models;

public sealed record SessionResponse(bool Authenticated, string? Email);

public sealed record WatchlistResponse(
    Guid Id,
    string Name,
    [property: GraphQLIgnore] IReadOnlyList<WatchlistItemResponse> Items)
{
    public static WatchlistResponse From(WatchListDto watchlist) => new(
        watchlist.Id,
        watchlist.Name,
        watchlist.Items.Select(WatchlistItemResponse.From).ToArray());
}

public sealed record WatchlistSummaryResponse(Guid Id, string Name, int ItemCount)
{
    public static WatchlistSummaryResponse From(WatchlistSummaryDto watchlist) =>
        new(watchlist.Id, watchlist.Name, watchlist.ItemCount);
}

public sealed record WatchlistItemResponse(
    Guid Id,
    long Isin,
    string Name,
    int ThemeId,
    WatchlistAssetType AssetType,
    string? StockSymbol,
    int? LazyPortfolioId)
{
    public string Ticker => Isin.ToString(System.Globalization.CultureInfo.InvariantCulture);

    public static WatchlistItemResponse From(WatchlistItemDto item) =>
        new(item.Id, item.Isin, item.Name, item.ThemeId,
            item.AssetType, item.StockSymbol, item.LazyPortfolioId);
}

public sealed record PersonalPortfolioResponse(
    Guid Id,
    string Name,
    [property: GraphQLIgnore] IReadOnlyList<PortfolioEtfPurchaseResponse> Purchases,
    [property: GraphQLIgnore] IReadOnlyList<PortfolioStockPurchaseResponse> StockPurchases)
{
    public static PersonalPortfolioResponse From(PersonalPortfolioDto portfolio) => new(
        portfolio.Id,
        portfolio.Name,
        portfolio.Purchases.Select(PortfolioEtfPurchaseResponse.From).ToArray(),
        portfolio.StockPurchases.Select(PortfolioStockPurchaseResponse.From).ToArray());
}

public sealed record PersonalPortfolioSummaryResponse(Guid Id, string Name)
{
    public static PersonalPortfolioSummaryResponse From(PersonalPortfolioSummaryDto portfolio) =>
        new(portfolio.Id, portfolio.Name);
}

public sealed record EtfThemeDetailResponse(string? Name, string? ImageUrl, string? Description)
{
    public static EtfThemeDetailResponse From(EtfThemeDetailDto theme) =>
        new(theme.Name, theme.ImageUrl, theme.Description);
}

public sealed record PortfolioEtfPurchaseResponse(
    Guid Id,
    long Isin,
    string Name,
    int ThemeId,
    decimal PricePerShare,
    decimal Shares)
{
    public static PortfolioEtfPurchaseResponse From(PortfolioEtfPurchaseDto purchase) => new(
        purchase.Id, purchase.Isin, purchase.Name, purchase.ThemeId, purchase.PricePerShare, purchase.Shares);
}

public sealed record PortfolioStockPurchaseResponse(
    Guid Id,
    string Symbol,
    string Name,
    decimal PricePerShare,
    decimal Shares)
{
    public static PortfolioStockPurchaseResponse From(PortfolioStockPurchaseDto purchase) => new(
        purchase.Id, purchase.Symbol, purchase.Name, purchase.PricePerShare, purchase.Shares);
}

internal static class GraphQlIdentity
{
    public static Guid RequireUserId(HttpContext? httpContext)
    {
        var userId = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (httpContext?.User.Identity?.IsAuthenticated != true || !Guid.TryParse(userId, out var id))
            throw GraphQlErrors.Create("Sign in is required.", "UNAUTHENTICATED");

        return id;
    }
}

internal static class GraphQlErrors
{
    public static GraphQLException Create(string message, string code) =>
        new(ErrorBuilder.New().SetMessage(message).SetCode(code).Build());

    public static async Task<TResponse> SendAsync<TResponse>(
        ISender sender,
        IRequest<TResponse> request,
        CancellationToken cancellationToken)
    {
        try
        {
            return await sender.Send(request, cancellationToken);
        }
        catch (ApplicationErrorException exception)
        {
            throw Create(exception.Message, exception.Code);
        }
    }
}