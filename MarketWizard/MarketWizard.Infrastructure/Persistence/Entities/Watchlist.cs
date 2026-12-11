namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class Watchlist
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public UserAccount User { get; set; } = null!;
    public List<WatchlistEtf> Etfs { get; set; } = [];
    public List<WatchlistStock> Stocks { get; set; } = [];
    public List<WatchlistLazyPortfolio> LazyPortfolios { get; set; } = [];
}