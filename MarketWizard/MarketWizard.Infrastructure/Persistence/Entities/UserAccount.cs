namespace MarketWizard.Infrastructure.Persistence.Entities;

public sealed class UserAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = null!;
    public string NormalizedEmail { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Watchlist> Watchlists { get; set; } = [];
    public List<PersonalPortfolio> Portfolios { get; set; } = [];
}