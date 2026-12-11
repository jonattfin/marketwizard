namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class Stock
{
    public string Symbol { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Exchange { get; set; } = null!;
    public string Sector { get; set; } = null!;
    public string Industry { get; set; } = null!;
    public string Currency { get; set; } = "USD";
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public List<StockOverviewSnapshot> OverviewSnapshots { get; set; } = [];
    public List<EtfStockHolding> EtfHoldings { get; set; } = [];
    public List<PortfolioStockPurchase> PortfolioPurchases { get; set; } = [];
    public List<WatchlistStock> WatchlistConnections { get; set; } = [];
}
