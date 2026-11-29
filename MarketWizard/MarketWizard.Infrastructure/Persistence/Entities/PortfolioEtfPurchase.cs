namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class PortfolioEtfPurchase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PortfolioId { get; set; }
    public int EtfThemeId { get; set; }
    public long Isin { get; set; }
    public decimal PricePerShare { get; set; }
    public decimal Shares { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public PersonalPortfolio Portfolio { get; set; } = null!;
    public EtfFund EtfFund { get; set; } = null!;
}