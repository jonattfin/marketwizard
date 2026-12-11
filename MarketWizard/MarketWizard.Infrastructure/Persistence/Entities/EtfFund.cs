namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class EtfFund
{
    public long Isin { get; set; }
    public int EtfThemeId { get; set; }
    public string Name { get; set; } = null!;
    public double FundSize { get; set; }
    public double Ter { get; set; }
    public string UseOfProfits { get; set; } = null!;
    public string FundDomicile { get; set; } = null!;
    public string ReplicationMethod { get; set; } = null!;
    public EtfTheme EtfTheme { get; set; } = null!;
    public List<EtfStockHolding> StockHoldings { get; set; } = [];
    public List<LazyPortfolioEtf> LazyPortfolioConnections { get; set; } = [];
    public List<WatchlistEtf> WatchlistConnections { get; set; } = [];
}