namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class WatchlistLazyPortfolio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WatchlistId { get; set; }
    public int LazyPortfolioId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    public Watchlist Watchlist { get; set; } = null!;
    public LazyPortfolio LazyPortfolio { get; set; } = null!;
}
