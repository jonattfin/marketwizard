namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class PortfolioStockPurchase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PortfolioId { get; set; }
    public string StockSymbol { get; set; } = null!;
    public decimal PricePerShare { get; set; }
    public decimal Shares { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public PersonalPortfolio Portfolio { get; set; } = null!;
    public Stock Stock { get; set; } = null!;
}
