using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Infrastructure.Persistence;

public sealed class MarketWizardContext(DbContextOptions<MarketWizardContext> options) : DbContext(options)
{
    public DbSet<CronJob> CronJobs => Set<CronJob>();
    public DbSet<LazyPortfolio> LazyPortfolios => Set<LazyPortfolio>();
    public DbSet<LazyPortfolioHolding> LazyPortfolioHoldings => Set<LazyPortfolioHolding>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LazyPortfolio>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<LazyPortfolioHolding>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<LazyPortfolioHolding>()
            .HasOne(x => x.LazyPortfolio).WithMany(x => x.Items)
            .HasForeignKey(x => x.LazyPortfolioId);
    }
}