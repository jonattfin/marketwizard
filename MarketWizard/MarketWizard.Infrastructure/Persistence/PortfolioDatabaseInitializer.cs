using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Infrastructure.Persistence;

public static class PortfolioDatabaseInitializer
{
    public static async Task InitializeAsync(MarketWizardContext db, CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "LazyPortfolios" (
                "Id" integer PRIMARY KEY, "Name" text NOT NULL, "Description" text,
                "OneDay" double precision NOT NULL, "Ytd" double precision NOT NULL,
                "DividendYield" double precision NOT NULL, "PerformanceRank" integer NOT NULL,
                "MaxDrawdown" double precision NOT NULL, "ExpenseRatio" double precision NOT NULL,
                "SharpeRatio" double precision NOT NULL, "IsSampleData" boolean NOT NULL
            );
            CREATE TABLE IF NOT EXISTS "LazyPortfolioHoldings" (
                "Id" integer PRIMARY KEY, "LazyPortfolioId" integer NOT NULL,
                "Weight" double precision NOT NULL, "Ticker" text NOT NULL, "Name" text NOT NULL,
                "Themes" text NOT NULL, "Type" integer NOT NULL,
                CONSTRAINT "FK_LazyPortfolioHoldings_LazyPortfolios_LazyPortfolioId"
                    FOREIGN KEY ("LazyPortfolioId") REFERENCES "LazyPortfolios" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_LazyPortfolioHoldings_LazyPortfolioId"
                ON "LazyPortfolioHoldings" ("LazyPortfolioId");
            """, cancellationToken);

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