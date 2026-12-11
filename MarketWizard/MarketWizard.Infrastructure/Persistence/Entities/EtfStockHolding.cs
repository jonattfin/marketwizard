namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class EtfStockHolding
{
    public int EtfThemeId { get; set; }
    public long Isin { get; set; }
    public string StockSymbol { get; set; } = null!;
    public double Weight { get; set; }
    public EtfFund EtfFund { get; set; } = null!;
    public Stock Stock { get; set; } = null!;
}
