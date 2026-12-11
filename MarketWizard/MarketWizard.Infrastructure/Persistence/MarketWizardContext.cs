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
    public DbSet<StockOverviewSnapshot> StockOverviewSnapshots => Set<StockOverviewSnapshot>();
    public DbSet<EtfStockHolding> EtfStockHoldings => Set<EtfStockHolding>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<WatchlistEtf> WatchlistEtfs => Set<WatchlistEtf>();
    public DbSet<WatchlistStock> WatchlistStocks => Set<WatchlistStock>();
    public DbSet<WatchlistLazyPortfolio> WatchlistLazyPortfolios => Set<WatchlistLazyPortfolio>();
    public DbSet<PersonalPortfolio> PersonalPortfolios => Set<PersonalPortfolio>();
    public DbSet<PortfolioEtfPurchase> PortfolioEtfPurchases => Set<PortfolioEtfPurchase>();
    public DbSet<PortfolioStockPurchase> PortfolioStockPurchases => Set<PortfolioStockPurchase>();
    public DbSet<LazyPortfolioEtf> LazyPortfolioEtfs => Set<LazyPortfolioEtf>();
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
        modelBuilder.Entity<StockOverviewSnapshot>().HasKey(x => x.Id);
        modelBuilder.Entity<StockOverviewSnapshot>().HasIndex(x => new { x.StockSymbol, x.AsOf });
        modelBuilder.Entity<StockOverviewSnapshot>()
            .HasOne(x => x.Stock).WithMany(x => x.OverviewSnapshots)
            .HasForeignKey(x => x.StockSymbol);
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
        modelBuilder.Entity<WatchlistEtf>().HasIndex(x => new { x.WatchlistId, x.EtfThemeId, x.Isin }).IsUnique();
        modelBuilder.Entity<WatchlistEtf>().HasOne(x => x.Watchlist).WithMany(x => x.Etfs)
            .HasForeignKey(x => x.WatchlistId);
        modelBuilder.Entity<WatchlistEtf>().HasOne(x => x.EtfFund).WithMany(x => x.WatchlistConnections)
            .HasForeignKey(x => new { x.EtfThemeId, x.Isin });
        modelBuilder.Entity<WatchlistStock>().HasIndex(x => new { x.WatchlistId, x.StockSymbol }).IsUnique();
        modelBuilder.Entity<WatchlistStock>().HasOne(x => x.Watchlist).WithMany(x => x.Stocks)
            .HasForeignKey(x => x.WatchlistId);
        modelBuilder.Entity<WatchlistStock>().HasOne(x => x.Stock).WithMany(x => x.WatchlistConnections)
            .HasForeignKey(x => x.StockSymbol);
        modelBuilder.Entity<WatchlistLazyPortfolio>().HasIndex(x => new { x.WatchlistId, x.LazyPortfolioId }).IsUnique();
        modelBuilder.Entity<WatchlistLazyPortfolio>().HasOne(x => x.Watchlist).WithMany(x => x.LazyPortfolios)
            .HasForeignKey(x => x.WatchlistId);
        modelBuilder.Entity<WatchlistLazyPortfolio>().HasOne(x => x.LazyPortfolio).WithMany(x => x.WatchlistConnections)
            .HasForeignKey(x => x.LazyPortfolioId);
        modelBuilder.Entity<PersonalPortfolio>().HasOne(x => x.User).WithMany(x => x.Portfolios)
            .HasForeignKey(x => x.UserId);
        modelBuilder.Entity<PortfolioEtfPurchase>().Property(x => x.PricePerShare).HasPrecision(18, 6);
        modelBuilder.Entity<PortfolioEtfPurchase>().Property(x => x.Shares).HasPrecision(18, 6);
        modelBuilder.Entity<PortfolioEtfPurchase>().HasOne(x => x.Portfolio).WithMany(x => x.Purchases)
            .HasForeignKey(x => x.PortfolioId);
        modelBuilder.Entity<PortfolioEtfPurchase>().HasOne(x => x.EtfFund).WithMany()
            .HasForeignKey(x => new { x.EtfThemeId, x.Isin });
        modelBuilder.Entity<PortfolioStockPurchase>().Property(x => x.PricePerShare).HasPrecision(18, 6);
        modelBuilder.Entity<PortfolioStockPurchase>().Property(x => x.Shares).HasPrecision(18, 6);
        modelBuilder.Entity<PortfolioStockPurchase>().HasOne(x => x.Portfolio).WithMany(x => x.StockPurchases)
            .HasForeignKey(x => x.PortfolioId);
        modelBuilder.Entity<PortfolioStockPurchase>().HasOne(x => x.Stock).WithMany(x => x.PortfolioPurchases)
            .HasForeignKey(x => x.StockSymbol);
        modelBuilder.Entity<LazyPortfolioEtf>().HasKey(x => new { x.LazyPortfolioId, x.EtfThemeId, x.Isin });
        modelBuilder.Entity<LazyPortfolioEtf>().HasOne(x => x.LazyPortfolio).WithMany(x => x.Etfs)
            .HasForeignKey(x => x.LazyPortfolioId);
        modelBuilder.Entity<LazyPortfolioEtf>().HasOne(x => x.EtfFund).WithMany(x => x.LazyPortfolioConnections)
            .HasForeignKey(x => new { x.EtfThemeId, x.Isin });
    }
}