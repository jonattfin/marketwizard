namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class EtfTheme
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Theme { get; set; } = null!;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public List<EtfFund> Items { get; set; } = [];
}