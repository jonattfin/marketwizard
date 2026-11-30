using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Modules.Catalog.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Catalog.Infrastructure.Persistence;

public static class EtfDatabaseInitializer
{
    public static async Task InitializeAsync(MarketWizardContext db, CancellationToken cancellationToken)
    {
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