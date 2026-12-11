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
    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<EtfStockHolding> EtfStockHoldings => Set<EtfStockHolding>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
    public DbSet<PersonalPortfolio> PersonalPortfolios => Set<PersonalPortfolio>();
    public DbSet<PortfolioEtfPurchase> PortfolioEtfPurchases => Set<PortfolioEtfPurchase>();
    public DbSet<DailySentimentSnapshot> FearAndGreedSnapshots => Set<DailySentimentSnapshot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CronJob>().HasIndex(x => x.Date);
        modelBuilder.Entity<CronJob>().Property(x => x.IndexPerformance).HasColumnType("jsonb");
        modelBuilder.Entity<CronJob>().Property(x => x.TopNews).HasColumnType("jsonb");
        modelBuilder.Entity<CronJob>().Property(x => x.SectorPerformance).HasColumnType("jsonb");
        modelBuilder.Entity<CronJob>().Property(x => x.MapPerformance).HasColumnType("jsonb");
        modelBuilder.Entity<CronJob>().Property(x => x.Gainers).HasColumnType("jsonb");
        modelBuilder.Entity<CronJob>().Property(x => x.Losers).HasColumnType("jsonb");
        modelBuilder.Entity<CronJob>().Property(x => x.TopIndustries).HasColumnType("jsonb");
        modelBuilder.Entity<CronJob>().Property(x => x.WorstIndustries).HasColumnType("jsonb");
        modelBuilder.Entity<DailySentimentSnapshot>().HasKey(x => x.Date);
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
        modelBuilder.Entity<Stock>().HasKey(x => x.Symbol);
        modelBuilder.Entity<Stock>().HasIndex(x => x.Name);
        modelBuilder.Entity<EtfStockHolding>().HasKey(x => new { x.EtfThemeId, x.Isin, x.StockSymbol });
        modelBuilder.Entity<EtfStockHolding>()
            .HasOne(x => x.EtfFund).WithMany(x => x.StockHoldings)
            .HasForeignKey(x => new { x.EtfThemeId, x.Isin });
        modelBuilder.Entity<EtfStockHolding>()
            .HasOne(x => x.Stock).WithMany(x => x.EtfHoldings)
            .HasForeignKey(x => x.StockSymbol);
        modelBuilder.Entity<UserAccount>().HasIndex(x => x.NormalizedEmail).IsUnique();
        modelBuilder.Entity<Watchlist>().HasOne(x => x.User).WithMany(x => x.Watchlists)
            .HasForeignKey(x => x.UserId);
        modelBuilder.Entity<WatchlistItem>().HasIndex(x => new { x.WatchlistId, x.EtfThemeId, x.Isin }).IsUnique();
        modelBuilder.Entity<WatchlistItem>().HasOne(x => x.Watchlist).WithMany(x => x.Items)
            .HasForeignKey(x => x.WatchlistId);
        modelBuilder.Entity<WatchlistItem>().HasOne(x => x.EtfFund).WithMany()
            .HasForeignKey(x => new { x.EtfThemeId, x.Isin });
        modelBuilder.Entity<PersonalPortfolio>().HasOne(x => x.User).WithMany(x => x.Portfolios)
            .HasForeignKey(x => x.UserId);
        modelBuilder.Entity<PortfolioEtfPurchase>().Property(x => x.PricePerShare).HasPrecision(18, 6);
        modelBuilder.Entity<PortfolioEtfPurchase>().Property(x => x.Shares).HasPrecision(18, 6);
        modelBuilder.Entity<PortfolioEtfPurchase>().HasOne(x => x.Portfolio).WithMany(x => x.Purchases)
            .HasForeignKey(x => x.PortfolioId);
        modelBuilder.Entity<PortfolioEtfPurchase>().HasOne(x => x.EtfFund).WithMany()
            .HasForeignKey(x => new { x.EtfThemeId, x.Isin });
    }
}