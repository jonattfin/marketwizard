namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class WatchlistStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WatchlistId { get; set; }
    public string StockSymbol { get; set; } = null!;
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    public Watchlist Watchlist { get; set; } = null!;
    public Stock Stock { get; set; } = null!;
}
