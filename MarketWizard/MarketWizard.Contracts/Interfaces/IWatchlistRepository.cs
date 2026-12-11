using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IWatchlistRepository
{
    Task<IReadOnlyList<WatchlistSummaryDto>> FetchWatchlists(Guid userId, CancellationToken cancellationToken = default);
    Task<WatchlistCountsDto> FetchSummary(Guid userId, CancellationToken cancellationToken = default);
    Task<WatchListDto?> FetchWatchlist(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<bool> WatchlistExists(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<WatchListDto> CreateWatchlist(Guid userId, string name, CancellationToken cancellationToken = default);
    Task<WatchListDto?> UpdateWatchlist(Guid userId, Guid id, string name, CancellationToken cancellationToken = default);
    Task<bool> DeleteWatchlist(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<AddWatchlistItemResult> AddEtfToWatchlist(Guid userId, Guid watchlistId, string theme, long isin,
        CancellationToken cancellationToken = default);
    Task<AddWatchlistItemResult> AddStockToWatchlist(Guid userId, Guid watchlistId, string symbol,
        CancellationToken cancellationToken = default);
    Task<AddWatchlistItemResult> AddLazyPortfolioToWatchlist(Guid userId, Guid watchlistId, int lazyPortfolioId,
        CancellationToken cancellationToken = default);
    Task<bool> RemoveWatchlistItem(Guid userId, Guid watchlistId, Guid itemId,
        CancellationToken cancellationToken = default);
}