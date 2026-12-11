using MarketWizard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Catalog.Infrastructure.Persistence;

public static class StockDatabaseInitializer
{
    public static async Task InitializeAsync(MarketWizardContext db, CancellationToken cancellationToken)
    {
        var stocks = new[]
        {
            ("AAPL", "Apple Inc.", "NASDAQ", "Technology", "Consumer Electronics"),
            ("MSFT", "Microsoft Corporation", "NASDAQ", "Technology", "Software"),
            ("NVDA", "NVIDIA Corporation", "NASDAQ", "Technology", "Semiconductors"),
            ("AMZN", "Amazon.com, Inc.", "NASDAQ", "Consumer Cyclical", "Internet Retail"),
            ("GOOGL", "Alphabet Inc.", "NASDAQ", "Communication Services", "Internet Content"),
            ("META", "Meta Platforms, Inc.", "NASDAQ", "Communication Services", "Internet Content"),
            ("TSLA", "Tesla, Inc.", "NASDAQ", "Consumer Cyclical", "Auto Manufacturers"),
            ("JPM", "JPMorgan Chase & Co.", "NYSE", "Financials", "Banks"),
            ("JNJ", "Johnson & Johnson", "NYSE", "Health Care", "Drug Manufacturers"),
            ("V", "Visa Inc.", "NYSE", "Financials", "Credit Services")
        };

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var (symbol, name, exchange, sector, industry) in stocks)
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO "Stocks" ("Symbol", "Name", "Exchange", "Sector", "Industry", "Currency", "Description", "ImageUrl")
                VALUES ({symbol}, {name}, {exchange}, {sector}, {industry}, {"USD"}, {"Catalog sample data. Add a licensed market-data provider for live quotes."}, {""})
                ON CONFLICT ("Symbol") DO NOTHING
                """, cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }
}
