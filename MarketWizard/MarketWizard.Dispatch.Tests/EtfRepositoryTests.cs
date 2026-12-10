using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Modules.Catalog.Infrastructure.Persistence;
using MarketWizard.Modules.Catalog.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class EtfRepositoryTests
{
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
        db.EtfThemes.Add(CreateTheme(1, "First", "first"));
        await db.SaveChangesAsync();

        var repository = new EtfRepository(db);
        IEtfRepository repositoryInterface = repository;

        Assert.Single(await repository.FetchEtfs());
        Assert.Single(await repositoryInterface.FetchEtfs());
        Assert.Single((await repositoryInterface.FetchEtfs(1, 10)).Items);
        Assert.NotNull(await repository.FetchEtfById("first"));
        Assert.NotNull(await repositoryInterface.FetchEtfById("first"));
    }

    [Fact]
    public async Task FetchEtfs_maps_themes_and_returns_stable_pages_and_total_count()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.EtfThemes.AddRange(CreateTheme(2, "Second", "second"), CreateTheme(1, "First", "first"));
        await db.SaveChangesAsync();

        var repository = new EtfRepository(db);
        var firstPage = await repository.FetchEtfs(1, 1, default);
        var secondPage = await repository.FetchEtfs(2, 1, default);
        var pastEnd = await repository.FetchEtfs(3, 1, default);

        Assert.Equal(2, firstPage.NumberOfEtfThemes);
        Assert.Equal(1, Assert.Single(firstPage.Items).Id);
        Assert.Equal("First", firstPage.Items[0].Name);
        Assert.Equal("first", firstPage.Items[0].Theme);
        Assert.Equal(2, secondPage.NumberOfEtfThemes);
        Assert.Equal(2, Assert.Single(secondPage.Items).Id);
        Assert.Equal(2, pastEnd.NumberOfEtfThemes);
        Assert.Empty(pastEnd.Items);
        Assert.Equal(new[] { 1, 2 }, (await repository.FetchEtfs(default)).Select(theme => theme.Id));
    }

    [Fact]
    public async Task FetchEtfById_maps_its_funds_in_order_and_returns_null_for_unknown_theme()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var theme = CreateTheme(4, "Defense", "Defense-ETFs");
        theme.Items.Add(CreateFund(4, 102, "Later fund", 20, 0.3));
        theme.Items.Add(CreateFund(4, 101, "First fund", 10, 0.2));
        db.EtfThemes.Add(theme);
        await db.SaveChangesAsync();

        var repository = new EtfRepository(db);

        var result = await repository.FetchEtfById("Defense-ETFs", default);

        Assert.NotNull(result);
        Assert.Equal("Defense", result.Name);
        Assert.Equal("Description", result.Description);
        Assert.Equal("image.png", result.ImageUrl);
        Assert.Collection(result.Items,
            item =>
            {
                Assert.Equal(101, item.Isin);
                Assert.Equal("First fund", item.Name);
                Assert.Equal(10, item.FundSize);
                Assert.Equal(0.2, item.Ter);
                Assert.Equal("Accumulating", item.UseOfProfits);
                Assert.Equal("Ireland", item.FundDomicile);
                Assert.Equal("Full replication", item.ReplicationMethod);
            },
            item => Assert.Equal(102, item.Isin));
        Assert.Null(await repository.FetchEtfById("missing", default));
    }

    [Fact]
    public async Task FetchEtfFund_returns_only_the_matching_theme_and_isin()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var theme = CreateTheme(4, "Defense", "Defense-ETFs");
        theme.Items.Add(CreateFund(4, 101, "First fund", 10, 0.2));
        db.EtfThemes.Add(theme);
        await db.SaveChangesAsync();

        var repository = new EtfRepository(db);

        var result = await repository.FetchEtfFund("Defense-ETFs", 101, default);

        Assert.NotNull(result);
        Assert.Equal(101, result.Isin);
        Assert.Equal("First fund", result.Name);
        Assert.Null(await repository.FetchEtfFund("Other", 101, default));
    }

    [Fact]
    public async Task FetchEtfThemeDetail_returns_metadata_without_fund_items()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var theme = CreateTheme(4, "Defense", "Defense-ETFs");
        theme.Items.Add(CreateFund(4, 101, "First fund", 10, 0.2));
        db.EtfThemes.Add(theme);
        await db.SaveChangesAsync();

        var result = await new EtfRepository(db).FetchEtfThemeDetail("Defense-ETFs", default);

        Assert.NotNull(result);
        Assert.Equal("Defense", result.Name);
        Assert.Equal("image.png", result.ImageUrl);
        Assert.Equal("Description", result.Description);
        Assert.Null(await new EtfRepository(db).FetchEtfThemeDetail("missing", default));
    }

    [Fact]
    public async Task FetchEtfs_handles_invalid_and_extreme_page_values()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        db.EtfThemes.Add(CreateTheme(1, "First", "first"));
        await db.SaveChangesAsync();

        var repository = new EtfRepository(db);

        Assert.Equal(1, Assert.Single((await repository.FetchEtfs(0, 0, default)).Items).Id);
        Assert.Empty((await repository.FetchEtfs(int.MaxValue, int.MaxValue, default)).Items);
    }

    [Fact]
    public async Task Fetch_methods_observe_cancellation_for_details_lists_and_page_queries()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var repository = new EtfRepository(db);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchEtfById("theme", cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchEtfs(cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchEtfs(1, 10, cancellation.Token));
    }

    [Fact]
    public async Task Initializer_seeds_themes_and_funds_once_without_overwriting_existing_data()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();

        await EtfDatabaseInitializer.InitializeAsync(db, CancellationToken.None);
        var seeded = await db.EtfThemes.SingleAsync(theme => theme.Id == 1);
        seeded.Name = "Customized theme";
        db.EtfThemes.Add(CreateTheme(20, "Custom theme", "custom"));
        await db.SaveChangesAsync();
        await EtfDatabaseInitializer.InitializeAsync(db, CancellationToken.None);

        Assert.Equal(6, await db.EtfThemes.CountAsync());
        Assert.Equal("Customized theme", (await db.EtfThemes.AsNoTracking().SingleAsync(theme => theme.Id == 1)).Name);
        Assert.Equal(3, await db.EtfFunds.CountAsync(fund => fund.EtfThemeId == 1));
        Assert.Equal(3, await db.EtfFunds.CountAsync(fund => fund.EtfThemeId == 5));
        Assert.Equal("custom", (await db.EtfThemes.AsNoTracking().SingleAsync(theme => theme.Id == 20)).Theme);
    }

    private static EtfTheme CreateTheme(int id, string name, string theme) => new()
    {
        Id = id,
        Name = name,
        Theme = theme,
        Description = "Description",
        ImageUrl = "image.png"
    };

    private static EtfFund CreateFund(int themeId, long isin, string name, double fundSize, double ter) => new()
    {
        EtfThemeId = themeId,
        Isin = isin,
        Name = name,
        FundSize = fundSize,
        Ter = ter,
        UseOfProfits = "Accumulating",
        FundDomicile = "Ireland",
        ReplicationMethod = "Full replication"
    };
}