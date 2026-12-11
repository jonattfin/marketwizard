using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MarketWizard.Modules.Workspace.Infrastructure.Repositories;

public sealed class WatchlistRepository(MarketWizardContext db) : IWatchlistRepository
{
    public async Task<IReadOnlyList<WatchlistSummaryDto>> FetchWatchlists(
        Guid userId, CancellationToken cancellationToken = default) =>
        await db.Watchlists.AsNoTracking()
            .Where(watchlist => watchlist.UserId == userId)
            .OrderBy(watchlist => watchlist.CreatedAt)
            .ThenBy(watchlist => watchlist.Id)
            .Select(watchlist => new WatchlistSummaryDto(
                watchlist.Id,
                watchlist.Name,
                watchlist.Etfs.Count + watchlist.Stocks.Count + watchlist.LazyPortfolios.Count))
            .ToArrayAsync(cancellationToken);

    public async Task<WatchlistCountsDto> FetchSummary(Guid userId, CancellationToken cancellationToken = default)
    {
        var watchlists = db.Watchlists.Where(watchlist => watchlist.UserId == userId);
        var watchlistCount = await watchlists.CountAsync(cancellationToken);
        var itemCount =
            await db.WatchlistEtfs.CountAsync(item => item.Watchlist.UserId == userId, cancellationToken)
            + await db.WatchlistStocks.CountAsync(item => item.Watchlist.UserId == userId, cancellationToken)
            + await db.WatchlistLazyPortfolios.CountAsync(item => item.Watchlist.UserId == userId, cancellationToken);
        return new WatchlistCountsDto(watchlistCount, itemCount);
    }

    public async Task<WatchListDto?> FetchWatchlist(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists.AsNoTracking()
            .Where(item => item.Id == id && item.UserId == userId)
            .Include(item => item.Etfs).ThenInclude(item => item.EtfFund)
            .Include(item => item.Stocks).ThenInclude(item => item.Stock)
            .Include(item => item.LazyPortfolios).ThenInclude(item => item.LazyPortfolio)
            .SingleOrDefaultAsync(cancellationToken);

        return watchlist is null ? null : ToDto(watchlist);
    }

    public Task<bool> WatchlistExists(Guid userId, Guid id, CancellationToken cancellationToken = default) =>
        db.Watchlists.AnyAsync(watchlist => watchlist.Id == id && watchlist.UserId == userId, cancellationToken);

    public async Task<WatchListDto> CreateWatchlist(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var watchlist = new Watchlist { UserId = userId, Name = name };
        db.Watchlists.Add(watchlist);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(watchlist);
    }

    public async Task<WatchListDto?> UpdateWatchlist(
        Guid userId,
        Guid id,
        string name,
        CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists
            .Include(item => item.Etfs).ThenInclude(item => item.EtfFund)
            .Include(item => item.Stocks).ThenInclude(item => item.Stock)
            .Include(item => item.LazyPortfolios).ThenInclude(item => item.LazyPortfolio)
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);
        if (watchlist is null)
            return null;

        watchlist.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(watchlist);
    }

    public async Task<bool> DeleteWatchlist(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(
            item => item.Id == id && item.UserId == userId,
            cancellationToken);
        if (watchlist is null)
            return false;

        db.Watchlists.Remove(watchlist);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<AddWatchlistItemResult> AddEtfToWatchlist(
        Guid userId, Guid watchlistId, string theme, long isin,
        CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(
            item => item.Id == watchlistId && item.UserId == userId, cancellationToken);
        if (watchlist is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.WatchlistNotFound);

        var fund = await db.EtfFunds.AsNoTracking()
            .Where(item => item.Isin == isin && item.EtfTheme.Theme == theme)
            .Select(item => new { item.EtfThemeId, item.Isin, item.Name })
            .SingleOrDefaultAsync(cancellationToken);
        if (fund is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.EtfNotFound);

        var duplicate = await db.WatchlistEtfs.AnyAsync(
            item => item.WatchlistId == watchlist.Id &&
                    item.EtfThemeId == fund.EtfThemeId &&
                    item.Isin == fund.Isin,
            cancellationToken);
        if (duplicate)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.AlreadyExists);

        var item = new WatchlistEtf
        {
            WatchlistId = watchlist.Id,
            EtfThemeId = fund.EtfThemeId,
            Isin = fund.Isin
        };
        db.WatchlistEtfs.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return new AddWatchlistItemResult(AddWatchlistItemStatus.Added,
            new WatchlistItemDto(item.Id, fund.Isin, fund.Name, fund.EtfThemeId));
    }

    public async Task<AddWatchlistItemResult> AddStockToWatchlist(
        Guid userId, Guid watchlistId, string symbol,
        CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(
            item => item.Id == watchlistId && item.UserId == userId, cancellationToken);
        if (watchlist is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.WatchlistNotFound);

        var stock = await db.Stocks.SingleOrDefaultAsync(
            item => item.Symbol == symbol, cancellationToken);
        if (stock is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.StockNotFound);

        if (await db.WatchlistStocks.AnyAsync(
                item => item.WatchlistId == watchlist.Id && item.StockSymbol == stock.Symbol,
                cancellationToken))
            return new AddWatchlistItemResult(AddWatchlistItemStatus.AlreadyExists);

        var item = new WatchlistStock { WatchlistId = watchlist.Id, StockSymbol = stock.Symbol };
        db.WatchlistStocks.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return new AddWatchlistItemResult(AddWatchlistItemStatus.Added,
            new WatchlistItemDto(item.Id, 0, stock.Name, 0,
                WatchlistAssetType.Stock, stock.Symbol));
    }

    public async Task<AddWatchlistItemResult> AddLazyPortfolioToWatchlist(
        Guid userId, Guid watchlistId, int lazyPortfolioId,
        CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(
            item => item.Id == watchlistId && item.UserId == userId, cancellationToken);
        if (watchlist is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.WatchlistNotFound);

        var portfolio = await db.LazyPortfolios.SingleOrDefaultAsync(
            item => item.Id == lazyPortfolioId, cancellationToken);
        if (portfolio is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.LazyPortfolioNotFound);

        if (await db.WatchlistLazyPortfolios.AnyAsync(
                item => item.WatchlistId == watchlist.Id && item.LazyPortfolioId == portfolio.Id,
                cancellationToken))
            return new AddWatchlistItemResult(AddWatchlistItemStatus.AlreadyExists);

        var item = new WatchlistLazyPortfolio
        {
            WatchlistId = watchlist.Id,
            LazyPortfolioId = portfolio.Id
        };
        db.WatchlistLazyPortfolios.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return new AddWatchlistItemResult(AddWatchlistItemStatus.Added,
            new WatchlistItemDto(item.Id, 0, portfolio.Name, 0,
                WatchlistAssetType.LazyPortfolio, LazyPortfolioId: portfolio.Id));
    }

    public async Task<bool> RemoveWatchlistItem(
        Guid userId,
        Guid watchlistId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        var etf = await db.WatchlistEtfs.SingleOrDefaultAsync(
            value => value.Id == itemId && value.WatchlistId == watchlistId && value.Watchlist.UserId == userId,
            cancellationToken);
        var stock = etf is null ? await db.WatchlistStocks.SingleOrDefaultAsync(
            value => value.Id == itemId && value.WatchlistId == watchlistId && value.Watchlist.UserId == userId,
            cancellationToken) : null;
        var lazyPortfolio = etf is null && stock is null ? await db.WatchlistLazyPortfolios.SingleOrDefaultAsync(
            value => value.Id == itemId && value.WatchlistId == watchlistId && value.Watchlist.UserId == userId,
            cancellationToken) : null;

        if (etf is not null) db.WatchlistEtfs.Remove(etf);
        else if (stock is not null) db.WatchlistStocks.Remove(stock);
        else if (lazyPortfolio is not null) db.WatchlistLazyPortfolios.Remove(lazyPortfolio);
        else return false;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static WatchListDto ToDto(Watchlist watchlist)
    {
        var items = watchlist.Etfs
            .Select(item => (AddedAt: item.AddedAt, Item: new WatchlistItemDto(
                item.Id, item.Isin, item.EtfFund.Name, item.EtfThemeId)))
            .Concat(watchlist.Stocks
                .Select(item => (AddedAt: item.AddedAt, Item: new WatchlistItemDto(
                    item.Id, 0, item.Stock.Name, 0,
                    WatchlistAssetType.Stock, item.StockSymbol))))
            .Concat(watchlist.LazyPortfolios
                .Select(item => (AddedAt: item.AddedAt, Item: new WatchlistItemDto(
                    item.Id, 0, item.LazyPortfolio.Name, 0,
                    WatchlistAssetType.LazyPortfolio, LazyPortfolioId: item.LazyPortfolioId))))
            .OrderBy(item => item.AddedAt)
            .ThenBy(item => item.Item.Id)
            .Select(item => item.Item)
            .ToArray();
        return new WatchListDto(watchlist.Id, watchlist.Name, items);
    }
}