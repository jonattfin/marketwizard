using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Modules.Catalog.Infrastructure.Repositories;
using MarketWizard.Modules.MarketData.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class PortfolioRepositoryTests
{
    [Fact]
    public async Task FetchAllLazyPortfolios_returns_ordered_mapped_items_and_observes_cancellation()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>().UseSqlite(connection).Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.LazyPortfolios.AddRange(CreatePortfolio(2, "Second"), CreatePortfolio(1, "First"));
        await db.SaveChangesAsync();
        var repository = new PortfolioRepository(db);

        var items = await repository.FetchAllLazyPortfolios();
        Assert.Equal(new[] { 1, 2 }, items.Select(item => item.Id));
        Assert.Equal(2, items[0].Items.Count);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repository.FetchAllLazyPortfolios(cancellation.Token));
    }

    [Fact]
    public async Task Fetch_methods_can_omit_optional_cancellation_token_through_concrete_and_interface_types()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.LazyPortfolios.AddRange(Enumerable.Range(1, 6)
            .Select(id => CreatePortfolio(id, $"Portfolio {id}")));
        await db.SaveChangesAsync();

        var repository = new PortfolioRepository(db);
        IPortfolioRepository repositoryInterface = repository;

        var concretePage = await repository.FetchLazyPortfolios();
        var interfacePage = await repositoryInterface.FetchLazyPortfolios();

        Assert.Equal(6, concretePage.NumberOfLazyPortfolios);
        Assert.Equal(5, concretePage.Items.Length);
        Assert.Equal(Enumerable.Range(1, 5), concretePage.Items.Select(item => item.Id));
        Assert.Equal(6, interfacePage.NumberOfLazyPortfolios);
        Assert.Equal(5, interfacePage.Items.Length);
        Assert.NotNull(await repository.FetchLazyPortfolioById(1));
        Assert.NotNull(await repositoryInterface.FetchLazyPortfolioById(1));
    }

    [Fact]
    public async Task FetchLazyPortfolios_maps_holdings_and_returns_stable_pages_and_total_count()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.LazyPortfolios.AddRange(CreatePortfolio(2, "Second"), CreatePortfolio(1, "First"));
        await db.SaveChangesAsync();

        var repository = new PortfolioRepository(db);
        var firstPage = await repository.FetchLazyPortfolios(1, 1, default);
        var secondPage = await repository.FetchLazyPortfolios(2, 1, default);
        var pastEnd = await repository.FetchLazyPortfolios(3, 1, default);

        Assert.Equal(2, firstPage.NumberOfLazyPortfolios);
        Assert.Equal(1, Assert.Single(firstPage.Items).Id);
        Assert.Equal("First", firstPage.Items[0].Name);
        Assert.Equal(0.25, firstPage.Items[0].OneDay);
        Assert.Equal(0.5, firstPage.Items[0].Ytd);
        Assert.Equal(1.5, firstPage.Items[0].DividendYield);
        Assert.Equal(3, firstPage.Items[0].PerformanceRank);
        Assert.Equal(4.5, firstPage.Items[0].MaxDrawdown);
        Assert.Equal(6.5, firstPage.Items[0].ExpenseRatio);
        Assert.Equal(7.5, firstPage.Items[0].SharpeRatio);
        Assert.Equal("Description", firstPage.Items[0].Description);
        Assert.Equal(2, firstPage.Items[0].Items.Count);
        var holding = firstPage.Items[0].Items[0];
        Assert.Equal(new LazyPortfolioItemDto(11, 40, "ABC", "Holding", "Technology", LazyItemType.S), holding);
        Assert.Equal(2, secondPage.NumberOfLazyPortfolios);
        Assert.Equal(2, Assert.Single(secondPage.Items).Id);
        Assert.Equal(2, pastEnd.NumberOfLazyPortfolios);
        Assert.Empty(pastEnd.Items);
    }

    [Fact]
    public async Task FetchLazyPortfolioById_returns_mapped_portfolio_or_null()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.LazyPortfolios.Add(CreatePortfolio(4, "Detail"));
        await db.SaveChangesAsync();

        var repository = new PortfolioRepository(db);

        var result = await repository.FetchLazyPortfolioById(4, default);

        Assert.NotNull(result);
        Assert.Equal(4, result.Id);
        Assert.Equal("Detail", result.Name);
        Assert.Equal(2, result.Items.Count);
        Assert.Null(await repository.FetchLazyPortfolioById(99, default));
    }

    [Fact]
    public async Task FetchLazyPortfolios_handles_invalid_and_extreme_page_values()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.LazyPortfolios.Add(CreatePortfolio(1, "First"));
        await db.SaveChangesAsync();

        var repository = new PortfolioRepository(db);

        Assert.Equal(1, Assert.Single((await repository.FetchLazyPortfolios(0, 0, default)).Items).Id);
        Assert.Empty((await repository.FetchLazyPortfolios(int.MaxValue, int.MaxValue, default)).Items);
    }

    [Fact]
    public async Task Fetch_methods_observe_cancellation_for_detail_count_and_page_queries()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var repository = new PortfolioRepository(db);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchLazyPortfolioById(1, cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchLazyPortfolios(1, 1, cancellation.Token));
    }

    [Fact]
    public async Task Separated_relations_connect_stocks_etfs_and_portfolios()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();

        var theme = new EtfTheme { Id = 1, Name = "S&P 500", Theme = "SP500" };
        var fund = new EtfFund
        {
            EtfThemeId = theme.Id,
            Isin = 123,
            Name = "Test ETF",
            FundSize = 100,
            Ter = 0.2,
            UseOfProfits = "Accumulating",
            FundDomicile = "Ireland",
            ReplicationMethod = "Physical",
            EtfTheme = theme
        };
        var stock = new Stock
        {
            Symbol = "AAPL",
            Name = "Apple",
            Exchange = "NASDAQ",
            Sector = "Technology",
            Industry = "Technology",
            Currency = "USD"
        };
        var user = new UserAccount
        {
            Email = "test@example.com",
            NormalizedEmail = "TEST@EXAMPLE.COM",
            PasswordHash = "hash"
        };
        var portfolio = new PersonalPortfolio { User = user, Name = "Separated" };
        var lazyPortfolio = new LazyPortfolio { Id = 1, Name = "Lazy" };

        db.AddRange(
            fund,
            stock,
            portfolio,
            lazyPortfolio,
            new EtfStockHolding
            {
                EtfFund = fund,
                Stock = stock,
                Weight = 5
            },
            new PortfolioEtfPurchase
            {
                Portfolio = portfolio,
                EtfFund = fund,
                EtfThemeId = theme.Id,
                Isin = fund.Isin,
                PricePerShare = 100,
                Shares = 2
            },
            new PortfolioStockPurchase
            {
                Portfolio = portfolio,
                Stock = stock,
                PricePerShare = 50,
                Shares = 3
            },
            new LazyPortfolioEtf
            {
                LazyPortfolio = lazyPortfolio,
                EtfFund = fund,
                Weight = 25
            });
        await db.SaveChangesAsync();

        Assert.Equal(1, await db.EtfStockHoldings.CountAsync());
        Assert.Equal(1, await db.PortfolioEtfPurchases.CountAsync());
        Assert.Equal(1, await db.PortfolioStockPurchases.CountAsync());
        Assert.Equal(1, await db.LazyPortfolioEtfs.CountAsync());
    }

    [Fact]
    public async Task Cron_job_repository_latest_read_observes_cancellation()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var repository = new CronJobRepository(db);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchIndicesPerformance(cancellation.Token));
    }

    private static LazyPortfolio CreatePortfolio(int id, string name) => new()
    {
        Id = id,
        Name = name,
        Description = "Description",
        OneDay = 0.25,
        Ytd = 0.5,
        DividendYield = 1.5,
        PerformanceRank = 3,
        MaxDrawdown = 4.5,
        ExpenseRatio = 6.5,
        SharpeRatio = 7.5,
        Items =
        [
            new LazyPortfolioHolding
            {
                Id = (id - 1) * 10 + 12,
                Weight = 60,
                Ticker = "XYZ",
                Name = "Later holding",
                Themes = "Industrials",
                Type = LazyItemType.F
            },
            new LazyPortfolioHolding
            {
                Id = (id - 1) * 10 + 11,
                Weight = 40,
                Ticker = "ABC",
                Name = "Holding",
                Themes = "Technology",
                Type = LazyItemType.S
            }
        ]
    };
}