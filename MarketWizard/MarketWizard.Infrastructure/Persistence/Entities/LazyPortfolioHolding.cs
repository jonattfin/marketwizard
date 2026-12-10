using MarketWizard.Contracts.Models;

namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class LazyPortfolioHolding
{
    public int Id { get; set; }
    public int LazyPortfolioId { get; set; }
    public LazyPortfolio LazyPortfolio { get; set; } = null!;
    public double Weight { get; set; }
    public string Ticker { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Themes { get; set; } = null!;
    public LazyItemType Type { get; set; }
}