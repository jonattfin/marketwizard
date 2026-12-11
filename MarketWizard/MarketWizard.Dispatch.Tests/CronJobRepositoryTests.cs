using System.Text.Json;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Modules.MarketData.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class CronJobRepositoryTests
{
    [Fact]
    public async Task Save_persists_all_snapshot_fields_and_fetches_them_back()
    {
        await using var fixture = await Fixture.CreateAsync();
        var snapshot = CreateSnapshot();
        await fixture.Repository.SaveAsync(snapshot);
        fixture.Db.ChangeTracker.Clear();

        var saved = await fixture.Db.CronJobs.SingleAsync();
        Assert.NotEqual(Guid.Empty, saved.Id);
        Assert.Equal(DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc), saved.Date);
        Assert.Equal(JsonSerializer.Serialize(snapshot.TopNews), saved.TopNews);
        Assert.Equal(JsonSerializer.Serialize(snapshot.IndicesPerformance), saved.IndexPerformance);
        Assert.Equal(JsonSerializer.Serialize(snapshot.SectorPerformance), saved.SectorPerformance);
        Assert.Equal(JsonSerializer.Serialize(snapshot.MapPerformance), saved.MapPerformance);
        Assert.Equal(JsonSerializer.Serialize(snapshot.TopIndustries), saved.TopIndustries);
        Assert.Equal(JsonSerializer.Serialize(snapshot.WorstIndustries), saved.WorstIndustries);
        Assert.Equal(JsonSerializer.Serialize(snapshot.Gainers), saved.Gainers);
        Assert.Equal(JsonSerializer.Serialize(snapshot.Losers), saved.Losers);
        Assert.Equal(snapshot.TopNews.Items, (await fixture.Repository.FetchTopNews()).Items);
        Assert.Equal(snapshot.IndicesPerformance.Items, (await fixture.Repository.FetchIndicesPerformance()).Items);
        Assert.Equal(snapshot.SectorPerformance.Items, (await fixture.Repository.FetchSectorPerformance([])).Items);
        var map = Assert.Single(await fixture.Repository.FetchMapPerformance());
        Assert.Equal(SectorType.Technology, map.Sector);
        Assert.Equal(snapshot.MapPerformance[0].Companies, map.Companies);
        Assert.Equal(snapshot.TopIndustries["1"].Items, (await fixture.Repository.FetchTopIndustries([], "1")).Items);
        Assert.Equal(snapshot.WorstIndustries["1"].Items, (await fixture.Repository.FetchWorstIndustries([], "1")).Items);
        Assert.Equal(snapshot.Gainers["1"].Items, (await fixture.Repository.FetchGainers([])).Items);
        Assert.Equal(snapshot.Losers["1"].Items, (await fixture.Repository.FetchLosers([])).Items);
    }

    [Fact]
    public async Task Save_upserts_one_snapshot_for_the_current_utc_day()
    {
        await using var fixture = await Fixture.CreateAsync();
        var first = CreateSnapshot();
        var second = new MarketSnapshot(
            new TopNewsDataDto([new(99, "replacement")]),
            first.IndicesPerformance,
            first.SectorPerformance,
            first.MapPerformance,
            first.TopIndustries,
            first.WorstIndustries,
            first.Gainers,
            first.Losers);

        await fixture.Repository.SaveAsync(first);
        await fixture.Repository.SaveAsync(second);

        Assert.Single(await fixture.Db.CronJobs.ToListAsync());
        Assert.Equal("replacement", Assert.Single((await fixture.Repository.FetchTopNews()).Items).Text);
    }

    [Fact]
    public async Task Empty_database_and_null_columns_return_empty_results()
    {
        await using var fixture = await Fixture.CreateAsync();
        await AssertEmpty(fixture.Repository);
        fixture.Db.CronJobs.Add(new CronJob { Id = Guid.NewGuid(), Date = DateTime.UtcNow });
        await fixture.Db.SaveChangesAsync();
        await AssertEmpty(fixture.Repository);
    }

    [Fact]
    public async Task Latest_row_is_selected_by_date_even_when_inserted_before_older_row()
    {
        await using var fixture = await Fixture.CreateAsync();
        fixture.Db.CronJobs.AddRange(
            new CronJob { Id = Guid.NewGuid(), Date = new DateTime(2025, 1, 2), TopNews = JsonSerializer.Serialize(new TopNewsDataDto([new(2, "new")])) },
            new CronJob { Id = Guid.NewGuid(), Date = new DateTime(2025, 1, 1), TopNews = JsonSerializer.Serialize(new TopNewsDataDto([new(1, "old")])) });
        await fixture.Db.SaveChangesAsync();

        Assert.Equal("new", Assert.Single((await fixture.Repository.FetchTopNews()).Items).Text);
        Assert.Empty((await fixture.Repository.FetchIndicesPerformance()).Items);
    }

    [Fact]
    public async Task Country_filters_are_case_insensitive_and_preserve_dates_and_order()
    {
        await using var fixture = await Fixture.CreateAsync();
        var snapshot = CreateSnapshot();
        await fixture.Repository.SaveAsync(snapshot);

        Assert.Equal(3, (await fixture.Repository.FetchTopNews(null)).Items.Count);
        Assert.Equal(3, (await fixture.Repository.FetchTopNews([])).Items.Count);
        var news = await fixture.Repository.FetchTopNews(["us", "US"]);
        Assert.Equal(new[] { 1, 3 }, news.Items.Select(item => item.Id));
        Assert.Equal(snapshot.TopNews.Date, news.Date);
        Assert.Single((await fixture.Repository.FetchSectorPerformance(["uS"])).Items);
        Assert.Single((await fixture.Repository.FetchTopIndustries(["us"], "1")).Items);
        Assert.Single((await fixture.Repository.FetchWorstIndustries(["us"], "1")).Items);
        Assert.Single((await fixture.Repository.FetchGainers(["us"])).Items);
        Assert.Single((await fixture.Repository.FetchLosers(["us"])).Items);
        Assert.Empty((await fixture.Repository.FetchTopNews(["missing"])).Items);
    }

    [Fact]
    public async Task Database_page_request_slices_filtered_items_and_returns_next_cursor()
    {
        await using var fixture = await Fixture.CreateAsync();
        await fixture.Repository.SaveAsync(CreateSnapshot());

        var first = await fixture.Repository.FetchTopNews(["US", "us"], default, 0, 1);
        Assert.Equal(new[] { 1 }, first.Items.Select(item => item.Id));
        Assert.True(first.Pagination?.HasNextPage);

        var second = await fixture.Repository.FetchTopNews(["US", "us"], default, 1, 1);
        Assert.Equal(new[] { 3 }, second.Items.Select(item => item.Id));
        Assert.False(second.Pagination?.HasNextPage);
    }

    [Fact]
    public async Task Periods_default_to_one_trim_whitespace_and_return_empty_for_missing_keys()
    {
        await using var fixture = await Fixture.CreateAsync();
        await fixture.Repository.SaveAsync(CreateSnapshot());
        Assert.Equal(1, Assert.Single((await fixture.Repository.FetchGainers([], "  ")).Items).Change);
        Assert.Equal(-1, Assert.Single((await fixture.Repository.FetchLosers([], null)).Items).Change);
        Assert.Equal(2, Assert.Single((await fixture.Repository.FetchTopIndustries([], " 2 ")).Items).Change);
        Assert.Equal(-2, Assert.Single((await fixture.Repository.FetchWorstIndustries([], "2")).Items).Change);
        Assert.Equal(2, Assert.Single((await fixture.Repository.FetchGainers([], "2")).Items).Change);
        Assert.Equal(-2, Assert.Single((await fixture.Repository.FetchLosers([], "2")).Items).Change);
        Assert.Empty((await fixture.Repository.FetchTopIndustries([], "missing")).Items);
        Assert.Empty((await fixture.Repository.FetchWorstIndustries([], "missing")).Items);
        Assert.Empty((await fixture.Repository.FetchGainers([], "missing")).Items);
        Assert.Empty((await fixture.Repository.FetchLosers([], "missing")).Items);
    }

    [Fact]
    public async Task Invalid_json_is_not_silently_discarded()
    {
        await using var fixture = await Fixture.CreateAsync();
        fixture.Db.CronJobs.Add(new CronJob { Id = Guid.NewGuid(), Date = DateTime.UtcNow, TopNews = "invalid", Gainers = "invalid" });
        await fixture.Db.SaveChangesAsync();
        await Assert.ThrowsAsync<JsonException>(() => fixture.Repository.FetchTopNews());
        await Assert.ThrowsAsync<JsonException>(() => fixture.Repository.FetchGainers([]));
    }

    [Fact]
    public async Task Save_and_fetch_observe_cancellation()
    {
        await using var fixture = await Fixture.CreateAsync();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Repository.SaveAsync(CreateSnapshot(), cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Repository.FetchTopNews(null, cancellation.Token));
        Assert.Empty(await fixture.Db.CronJobs.ToListAsync());
    }

    private static async Task AssertEmpty(CronJobRepository repository)
    {
        Assert.Empty((await repository.FetchTopNews()).Items);
        Assert.Empty((await repository.FetchIndicesPerformance()).Items);
        Assert.Empty((await repository.FetchSectorPerformance([])).Items);
        Assert.Empty(await repository.FetchMapPerformance());
        Assert.Empty((await repository.FetchTopIndustries([], "1")).Items);
        Assert.Empty((await repository.FetchWorstIndustries([], "1")).Items);
        Assert.Empty((await repository.FetchGainers([])).Items);
        Assert.Empty((await repository.FetchLosers([])).Items);
    }

    private static MarketSnapshot CreateSnapshot()
    {
        var date = new DateTime(2025, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        return new MarketSnapshot(
            new TopNewsDataDto([new(1, "first", Country: "US"), new(2, "unknown"), new(3, "third", Country: "us")], date),
            new IndicePerformanceDataDto([new(1, "Index", "US", 1.5, 100)], date),
            new SectorPerformanceDataDto([new(SectorType.Energy, 1, "US"), new(SectorType.Technology, 2, "CA")], date),
            [new TreeMapDto(SectorType.Technology, [new TreeMapCompanyDto("Company", 3)])],
            new() { ["1"] = new([new(SectorType.Energy, 1, "US")], date), ["2"] = new([new(SectorType.Technology, 2, "CA")], date) },
            new() { ["1"] = new([new(SectorType.Energy, -1, "US")], date), ["2"] = new([new(SectorType.Technology, -2, "CA")], date) },
            new() { ["1"] = new([new(SectorType.Energy, 1, "US")], date), ["2"] = new([new(SectorType.Technology, 2, "CA")], date) },
            new() { ["1"] = new([new(SectorType.Energy, -1, "US")], date), ["2"] = new([new(SectorType.Technology, -2, "CA")], date) });
    }

    private sealed class Fixture(SqliteConnection connection, MarketWizardContext db) : IAsyncDisposable
    {
        public MarketWizardContext Db { get; } = db;
        public CronJobRepository Repository { get; } = new(db);

        public static async Task<Fixture> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<MarketWizardContext>().UseSqlite(connection).Options;
            var db = new MarketWizardContext(options);
            await db.Database.EnsureCreatedAsync();
            return new Fixture(connection, db);
        }

        public async ValueTask DisposeAsync()
        {
            await Db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}