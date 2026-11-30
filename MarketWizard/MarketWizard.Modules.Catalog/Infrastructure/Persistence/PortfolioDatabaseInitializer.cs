using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Modules.Catalog.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Catalog.Infrastructure.Persistence;

public static class PortfolioDatabaseInitializer
{
    public static async Task InitializeAsync(MarketWizardContext db, CancellationToken cancellationToken)
    {
        var samples = PortfolioRepository.CreateSeedData();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var sample in samples)
        {
            var inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO "LazyPortfolios" ("Id", "Name", "Description", "OneDay", "Ytd", "DividendYield", "PerformanceRank", "MaxDrawdown", "ExpenseRatio", "SharpeRatio", "IsSampleData")
                VALUES ({sample.Id}, {sample.Name}, {sample.Description}, {sample.OneDay}, {sample.Ytd}, {sample.DividendYield}, {sample.PerformanceRank}, {sample.MaxDrawdown}, {sample.ExpenseRatio}, {sample.SharpeRatio}, {true})
                ON CONFLICT ("Id") DO NOTHING
                """, cancellationToken);
            if (inserted == 0) continue;

            foreach (var item in sample.Items)
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO "LazyPortfolioHoldings" ("Id", "LazyPortfolioId", "Weight", "Ticker", "Name", "Themes", "Type")
                    VALUES ({item.Id}, {sample.Id}, {item.Weight}, {item.Ticker}, {item.Name}, {item.Themes}, {(int)item.Type})
                    ON CONFLICT ("Id") DO NOTHING
                    """, cancellationToken);
            }
        }
        await transaction.CommitAsync(cancellationToken);
    }
}