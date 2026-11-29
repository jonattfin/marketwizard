using MarketWizard.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Infrastructure.Persistence;

public static class EtfDatabaseInitializer
{
    public static async Task InitializeAsync(MarketWizardContext db, CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "EtfThemes" (
                "Id" integer PRIMARY KEY, "Name" text NOT NULL, "Theme" text NOT NULL UNIQUE,
                "Description" text, "ImageUrl" text
            );
            CREATE TABLE IF NOT EXISTS "EtfFunds" (
                "EtfThemeId" integer NOT NULL, "Isin" bigint NOT NULL, "Name" text NOT NULL,
                "FundSize" double precision NOT NULL, "Ter" double precision NOT NULL,
                "UseOfProfits" text NOT NULL, "FundDomicile" text NOT NULL,
                "ReplicationMethod" text NOT NULL,
                PRIMARY KEY ("EtfThemeId", "Isin"),
                CONSTRAINT "FK_EtfFunds_EtfThemes_EtfThemeId"
                    FOREIGN KEY ("EtfThemeId") REFERENCES "EtfThemes" ("Id") ON DELETE CASCADE
            );
            """, cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var theme in EtfRepository.CreateSeedData())
        {
            var inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO "EtfThemes" ("Id", "Name", "Theme", "Description", "ImageUrl")
                VALUES ({theme.Id}, {theme.Name}, {theme.Theme}, {theme.Description}, {theme.ImageUrl})
                ON CONFLICT DO NOTHING
                """, cancellationToken);
            if (inserted == 0) continue;

            foreach (var item in theme.Items)
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO "EtfFunds" ("EtfThemeId", "Isin", "Name", "FundSize", "Ter", "UseOfProfits", "FundDomicile", "ReplicationMethod")
                    VALUES ({theme.Id}, {item.Isin}, {item.Name}, {item.FundSize}, {item.Ter}, {item.UseOfProfits}, {item.FundDomicile}, {item.ReplicationMethod})
                    ON CONFLICT DO NOTHING
                    """, cancellationToken);
            }
        }

        await transaction.CommitAsync(cancellationToken);
    }
}