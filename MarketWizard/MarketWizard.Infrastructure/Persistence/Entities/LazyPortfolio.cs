namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class LazyPortfolio
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public double OneDay { get; set; }
    public double Ytd { get; set; }
    public double DividendYield { get; set; }
    public int PerformanceRank { get; set; }
    public double MaxDrawdown { get; set; }
    public double ExpenseRatio { get; set; }
    public double SharpeRatio { get; set; }
    public bool IsSampleData { get; set; }
    public List<LazyPortfolioHolding> Items { get; set; } = [];
    public List<LazyPortfolioEtf> Etfs { get; set; } = [];
    public List<WatchlistLazyPortfolio> WatchlistConnections { get; set; } = [];
}