using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Workspace.Application.Queries;

public record GetWatchlistsQuery(Guid UserId) : IRequest<IReadOnlyList<WatchlistSummaryDto>>;
public record GetWatchlistQuery(Guid UserId, Guid Id) : IRequest<WatchListDto?>;

public class GetWatchlistsHandler(MarketWizardContext db) : IRequestHandler<GetWatchlistsQuery, IReadOnlyList<WatchlistSummaryDto>>
{
    public async Task<IReadOnlyList<WatchlistSummaryDto>> Handle(GetWatchlistsQuery request, CancellationToken cancellationToken)
    {
        var items = await db.Watchlists.AsNoTracking().Where(x => x.UserId == request.UserId)
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new WatchlistSummaryDto(x.Id, x.Name, x.Etfs.Count + x.Stocks.Count + x.LazyPortfolios.Count))
            .ToArrayAsync(cancellationToken);
        return items;
    }
}

public class GetWatchlistHandler(MarketWizardContext db) : IRequestHandler<GetWatchlistQuery, WatchListDto?>
{
    public async Task<WatchListDto?> Handle(GetWatchlistQuery request, CancellationToken cancellationToken)
    {
        var watchlist = await db.Watchlists.AsNoTracking().Where(x => x.Id == request.Id && x.UserId == request.UserId)
            .Include(x => x.Etfs).ThenInclude(x => x.EtfFund)
            .Include(x => x.Stocks).ThenInclude(x => x.Stock)
            .Include(x => x.LazyPortfolios).ThenInclude(x => x.LazyPortfolio)
            .SingleOrDefaultAsync(cancellationToken);
        return watchlist is null ? null : WorkspaceMappings.ToWatchlist(watchlist);
    }
}

internal static class WorkspaceMappings
{
    public static WatchListDto ToWatchlist(Watchlist watchlist)
    {
        var items = watchlist.Etfs.Select(x => (x.AddedAt, new WatchlistItemDto(x.Id, x.Isin, x.EtfFund.Name, x.EtfThemeId)))
            .Concat(watchlist.Stocks.Select(x => (x.AddedAt, new WatchlistItemDto(x.Id, 0, x.Stock.Name, 0, WatchlistAssetType.Stock, x.StockSymbol))))
            .Concat(watchlist.LazyPortfolios.Select(x => (x.AddedAt, new WatchlistItemDto(x.Id, 0, x.LazyPortfolio.Name, 0, WatchlistAssetType.LazyPortfolio, LazyPortfolioId: x.LazyPortfolioId))))
            .OrderBy(x => x.AddedAt).ThenBy(x => x.Item2.Id).Select(x => x.Item2).ToArray();
        return new WatchListDto(watchlist.Id, watchlist.Name, items);
    }

    public static PersonalPortfolioDto ToPortfolio(PersonalPortfolio portfolio) => new(
        portfolio.Id,
        portfolio.Name,
        portfolio.Purchases.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new PortfolioEtfPurchaseDto(x.Id, x.Isin, x.EtfFund.Name, x.EtfThemeId, x.PricePerShare, x.Shares)).ToArray(),
        portfolio.StockPurchases.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new PortfolioStockPurchaseDto(x.Id, x.StockSymbol, x.Stock.Name, x.PricePerShare, x.Shares)).ToArray());
}