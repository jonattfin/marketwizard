using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Infrastructure.Persistence;

public sealed class MarketWizardContext(DbContextOptions<MarketWizardContext> options) : DbContext(options)
{
    public DbSet<CronJob> CronJobs => Set<CronJob>();
    public DbSet<LazyPortfolio> LazyPortfolios => Set<LazyPortfolio>();
    public DbSet<LazyPortfolioHolding> LazyPortfolioHoldings => Set<LazyPortfolioHolding>();
    public DbSet<EtfTheme> EtfThemes => Set<EtfTheme>();
    public DbSet<EtfFund> EtfFunds => Set<EtfFund>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CronJob>().HasIndex(x => x.Date);
        modelBuilder.Entity<LazyPortfolio>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<LazyPortfolioHolding>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<LazyPortfolioHolding>()
            .HasOne(x => x.LazyPortfolio).WithMany(x => x.Items)
            .HasForeignKey(x => x.LazyPortfolioId);
        modelBuilder.Entity<EtfTheme>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<EtfTheme>().HasIndex(x => x.Theme).IsUnique();
        modelBuilder.Entity<EtfFund>().HasKey(x => new { x.EtfThemeId, x.Isin });
        modelBuilder.Entity<EtfFund>()
            .HasOne(x => x.EtfTheme).WithMany(x => x.Items)
            .HasForeignKey(x => x.EtfThemeId);
        modelBuilder.Entity<UserAccount>().HasIndex(x => x.NormalizedEmail).IsUnique();
        modelBuilder.Entity<Watchlist>().HasOne(x => x.User).WithMany(x => x.Watchlists)
            .HasForeignKey(x => x.UserId);
        modelBuilder.Entity<WatchlistItem>().HasIndex(x => new { x.WatchlistId, x.EtfThemeId, x.Isin }).IsUnique();
        modelBuilder.Entity<WatchlistItem>().HasOne(x => x.Watchlist).WithMany(x => x.Items)
            .HasForeignKey(x => x.WatchlistId);
        modelBuilder.Entity<WatchlistItem>().HasOne(x => x.EtfFund).WithMany()
            .HasForeignKey(x => new { x.EtfThemeId, x.Isin });
    }
}