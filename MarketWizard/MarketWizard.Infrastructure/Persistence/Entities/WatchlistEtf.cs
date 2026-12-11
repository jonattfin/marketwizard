namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class WatchlistEtf
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WatchlistId { get; set; }
    public int EtfThemeId { get; set; }
    public long Isin { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    public Watchlist Watchlist { get; set; } = null!;
    public EtfFund EtfFund { get; set; } = null!;
}
