namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class LazyPortfolioEtf
{
    public int LazyPortfolioId { get; set; }
    public int EtfThemeId { get; set; }
    public long Isin { get; set; }
    public double Weight { get; set; }
    public LazyPortfolio LazyPortfolio { get; set; } = null!;
    public EtfFund EtfFund { get; set; } = null!;
}
