namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class DailySentimentSnapshot
{
    public DateTime Date { get; set; }
    public string Data { get; set; } = string.Empty;
}