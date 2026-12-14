using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence.Entities;

namespace MarketWizard.Modules.Workspace.Application;

internal static class WorkspaceMappings
{
    public static WatchListDto ToWatchlist(Watchlist watchlist)
    {
        var items = watchlist.Etfs
            .Select(x => (x.AddedAt, new WatchlistItemDto(x.Id, x.Isin, x.EtfFund.Name, x.EtfThemeId)))
            .Concat(watchlist.Stocks
                .Select(x => (x.AddedAt, new WatchlistItemDto(x.Id, 0, x.Stock.Name, 0, WatchlistAssetType.Stock, x.StockSymbol))))
            .Concat(watchlist.LazyPortfolios
                .Select(x => (x.AddedAt, new WatchlistItemDto(x.Id, 0, x.LazyPortfolio.Name, 0,
                    WatchlistAssetType.LazyPortfolio, LazyPortfolioId: x.LazyPortfolioId))))
            .OrderBy(x => x.AddedAt)
            .ThenBy(x => x.Item2.Id)
            .Select(x => x.Item2)
            .ToArray();
        return new WatchListDto(watchlist.Id, watchlist.Name, items);
    }

    public static PersonalPortfolioDto ToPortfolio(PersonalPortfolio portfolio) => new(
        portfolio.Id,
        portfolio.Name,
        portfolio.Purchases.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new PortfolioEtfPurchaseDto(x.Id, x.Isin, x.EtfFund.Name, x.EtfThemeId,
                x.PricePerShare, x.Shares)).ToArray(),
        portfolio.StockPurchases.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new PortfolioStockPurchaseDto(x.Id, x.StockSymbol, x.Stock.Name,
                x.PricePerShare, x.Shares)).ToArray());
}
