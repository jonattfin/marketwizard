namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class StockOverviewSnapshot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string StockSymbol { get; set; } = null!;
    public Stock Stock { get; set; } = null!;
    public double? MarketCapitalization { get; set; }
    public double? DividendYield { get; set; }
    public double? PriceToEarningsTtm { get; set; }
    public double? BasicEpsTtm { get; set; }
    public double? NetIncome { get; set; }
    public double? Revenue { get; set; }
    public double? SharesFloat { get; set; }
    public double? Beta1y { get; set; }
    public DateTime? NextReportDate { get; set; }
    public string? ReportPeriod { get; set; }
    public double? EpsEstimate { get; set; }
    public double? RevenueEstimate { get; set; }
    public int? EmployeeCount { get; set; }
    public double? EmployeeChange { get; set; }
    public double? RevenuePerEmployee { get; set; }
    public double? NetIncomePerEmployee { get; set; }
    public string? Ceo { get; set; }
    public string? Headquarters { get; set; }
    public int? FoundedYear { get; set; }
    public DateTime? IpoDate { get; set; }
    public string? Website { get; set; }
    public string? CfiCode { get; set; }
    public string? Isin { get; set; }
    public string? DataSource { get; set; }
    public DateTime AsOf { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
