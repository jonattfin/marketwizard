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
                watchlist.Items.Count))
            .ToArrayAsync(cancellationToken);

    public async Task<WatchlistCountsDto> FetchSummary(Guid userId, CancellationToken cancellationToken = default)
    {
        var watchlists = db.Watchlists.Where(watchlist => watchlist.UserId == userId);
        var watchlistCount = await watchlists.CountAsync(cancellationToken);
        var itemCount = await db.WatchlistItems
            .Where(item => item.Watchlist.UserId == userId)
            .CountAsync(cancellationToken);
        return new WatchlistCountsDto(watchlistCount, itemCount);
    }

    public async Task<WatchListDto?> FetchWatchlist(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists.AsNoTracking()
            .Where(item => item.Id == id && item.UserId == userId)
            .Include(item => item.Items)
            .ThenInclude(item => item.EtfFund)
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
            .Include(item => item.Items)
            .ThenInclude(item => item.EtfFund)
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
        Guid userId,
        Guid watchlistId,
        string theme,
        long isin,
        CancellationToken cancellationToken = default)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(
            item => item.Id == watchlistId && item.UserId == userId,
            cancellationToken);
        if (watchlist is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.WatchlistNotFound);

        var fund = await db.EtfFunds.AsNoTracking()
            .Where(item => item.Isin == isin && item.EtfTheme.Theme == theme)
            .Select(item => new { item.EtfThemeId, item.Isin, item.Name })
            .SingleOrDefaultAsync(cancellationToken);
        if (fund is null)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.EtfNotFound);

        var duplicate = await db.WatchlistItems.AnyAsync(
            item => item.WatchlistId == watchlist.Id && item.EtfThemeId == fund.EtfThemeId && item.Isin == fund.Isin,
            cancellationToken);
        if (duplicate)
            return new AddWatchlistItemResult(AddWatchlistItemStatus.AlreadyExists);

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
            return new AddWatchlistItemResult(AddWatchlistItemStatus.AlreadyExists);
        }

        return new AddWatchlistItemResult(AddWatchlistItemStatus.Added,
            new WatchlistItemDto(item.Id, fund.Isin, fund.Name, fund.EtfThemeId));
    }

    public async Task<bool> RemoveWatchlistItem(
        Guid userId,
        Guid watchlistId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        var item = await db.WatchlistItems.SingleOrDefaultAsync(
            value => value.Id == itemId && value.WatchlistId == watchlistId && value.Watchlist.UserId == userId,
            cancellationToken);
        if (item is null)
            return false;

        db.WatchlistItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static WatchListDto ToDto(Watchlist watchlist) => new(
        watchlist.Id,
        watchlist.Name,
        watchlist.Items.OrderBy(item => item.AddedAt)
            .ThenBy(item => item.Id)
            .Select(item => new WatchlistItemDto(item.Id, item.Isin, item.EtfFund.Name, item.EtfThemeId))
            .ToArray());
}