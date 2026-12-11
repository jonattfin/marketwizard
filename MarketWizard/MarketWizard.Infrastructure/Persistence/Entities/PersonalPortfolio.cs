namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class PersonalPortfolio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public UserAccount User { get; set; } = null!;
    public List<PortfolioEtfPurchase> Purchases { get; set; } = [];
    public List<PortfolioStockPurchase> StockPurchases { get; set; } = [];
}