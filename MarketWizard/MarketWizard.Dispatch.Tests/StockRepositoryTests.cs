using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Modules.Catalog.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class StockRepositoryTests
{
    [Fact]
    public async Task FetchStocks_filters_pages_and_finds_a_stock_by_symbol()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Stocks.AddRange(
            CreateStock("AAPL", "Apple Inc.", "Technology"),
            CreateStock("MSFT", "Microsoft Corporation", "Technology"),
            CreateStock("JPM", "JPMorgan Chase & Co.", "Financials"));
        await db.SaveChangesAsync();

        var repository = new StockRepository(db);
        IStockRepository repositoryInterface = repository;

        var technology = await repository.FetchStocks(1, 10, "Technology");
        var microsoft = await repositoryInterface.FetchStock("MSFT");
        var page = await repositoryInterface.FetchStocks(2, 1, null);

        Assert.Equal(2, technology.NumberOfStocks);
        Assert.Equal(2, technology.Items.Length);
        Assert.NotNull(microsoft);
        Assert.Equal("Microsoft Corporation", microsoft.Name);
        Assert.Single(page.Items);
        Assert.Equal("JPM", page.Items[0].Symbol);
    }

    [Fact]
    public async Task FetchStock_returns_null_for_unknown_or_lowercase_missing_symbols()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();

        var repository = new StockRepository(db);

        Assert.Null(await repository.FetchStock("AAPL"));
    }

    [Fact]
    public async Task FetchStock_returns_latest_overview_snapshot()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Stocks.Add(CreateStock("AAPL", "Apple Inc.", "Technology"));
        db.StockOverviewSnapshots.AddRange(
            new StockOverviewSnapshot
            {
                StockSymbol = "AAPL",
                MarketCapitalization = 1_000_000_000,
                Revenue = 100_000_000,
                AsOf = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new StockOverviewSnapshot
            {
                StockSymbol = "AAPL",
                MarketCapitalization = 2_000_000_000,
                Revenue = 200_000_000,
                AsOf = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        await db.SaveChangesAsync();

        var stock = await new StockRepository(db).FetchStock("aapl");

        Assert.NotNull(stock);
        Assert.NotNull(stock.Overview);
        Assert.Equal(2_000_000_000, stock.Overview.MarketCapitalization);
        Assert.Equal(200_000_000, stock.Overview.Revenue);
    }

    private static Stock CreateStock(string symbol, string name, string sector) => new()
    {
        Symbol = symbol,
        Name = name,
        Exchange = "NASDAQ",
        Sector = sector,
        Industry = "Test industry",
        Currency = "USD",
        Description = "Test stock"
    };
}
