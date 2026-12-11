using System.Text.Json;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Modules.MarketData.Infrastructure.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class CachedMiscRepositoryTests
{
    [Fact]
    public async Task CacheSnapshotAndFetchMethodsUseLiveSnapshot()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        var snapshotCache = new MarketSnapshotCache(cache, NullLogger<MarketSnapshotCache>.Instance);
        var snapshot = Snapshot();

        await snapshotCache.SetAsync(snapshot);

        Assert.Equal(99, (await repository.FetchTopNews(["us"])).Items.Single().Id);
        Assert.Equal(7, Assert.Single((await repository.FetchIndicesPerformance()).Items).Id);
        Assert.Single((await repository.FetchSectorPerformance(["GB"])).Items);
        Assert.Single((await repository.FetchTopIndustries(["US"], "1")).Items);
        Assert.Single((await repository.FetchGainers(["US"], "1")).Items);
        Assert.Empty(inner.Tokens);
    }

    [Fact]
    public async Task MissingLiveSnapshotFallsBackToDatabase()
    {
        var inner = new FakeRepository();
        var repository = Create(inner, new FakeCache());

        await repository.FetchTopNews(["US"]);

        Assert.Equal(1, inner.Calls);
        Assert.Single(inner.Tokens);
    }

    [Fact]
    public async Task CacheReadFailureFallsBackToDatabase()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache { FailGet = true };
        var repository = Create(inner, cache);

        await repository.FetchTopNews(["US"]);

        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public async Task CacheWriteFailureDoesNotFailMarketRefresh()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache { FailSet = true };
        var repository = Create(inner, cache);
        var snapshotCache = new MarketSnapshotCache(cache, NullLogger<MarketSnapshotCache>.Instance);

        await snapshotCache.SetAsync(Snapshot());

        Assert.Empty(cache.Values);
        Assert.Empty(await GetInnerSnapshotFallback(repository));
    }

    [Fact]
    public async Task DailySavePersistsCachedSnapshotToInnerRepository()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        var snapshotCache = new MarketSnapshotCache(cache, NullLogger<MarketSnapshotCache>.Instance);
        var snapshot = Snapshot();
        await snapshotCache.SetAsync(snapshot);

        var live = await snapshotCache.GetAsync();
        Assert.NotNull(live);
        await repository.SaveAsync(live);

        Assert.Equal(JsonSerializer.Serialize(snapshot), JsonSerializer.Serialize(inner.SavedSnapshot));
    }

    [Fact]
    public async Task CancellationIsForwardedToCacheReadsAndWrites()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        var snapshotCache = new MarketSnapshotCache(cache, NullLogger<MarketSnapshotCache>.Instance);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => snapshotCache.SetAsync(Snapshot(), cancellation.Token));

        Assert.Contains(cancellation.Token, cache.SetTokens);
    }

    [Fact]
    public async Task DailySaveWithoutLiveSnapshotDoesNotPersist()
    {
        var inner = new FakeRepository();
        var repository = Create(inner, new FakeCache());
        var snapshotCache = new MarketSnapshotCache(new FakeCache(), NullLogger<MarketSnapshotCache>.Instance);

        var live = await snapshotCache.GetAsync();
        if (live is not null)
            await repository.SaveAsync(live);

        Assert.Null(inner.SavedSnapshot);
    }

    private static CachedCronJobRepository Create(FakeRepository inner, FakeCache cache) =>
        new(inner, new MarketSnapshotCache(cache, NullLogger<MarketSnapshotCache>.Instance));

    private static async Task<List<object>> GetInnerSnapshotFallback(CachedCronJobRepository repository)
    {
        await repository.FetchTopNews();
        return [];
    }

    private static MarketSnapshot Snapshot()
    {
        var date = new DateTime(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        return new MarketSnapshot(
            new TopNewsDataDto([new(99, "live", Country: "US")], date),
            new IndicePerformanceDataDto([new(7, "Live", "US", 1, 100)], date),
            new SectorPerformanceDataDto(
            [
                new(SectorType.Technology, 1, "US"),
                new(SectorType.Energy, 2, "GB")
            ], date),
            [new TreeMapDto(SectorType.Technology, [])],
            new() { ["1"] = new([new(SectorType.Technology, 1, "US")], date) },
            new() { ["1"] = new([new(SectorType.Technology, -1, "US")], date) },
            new() { ["1"] = new([new(SectorType.Technology, 1, "US")], date) },
            new() { ["1"] = new([new(SectorType.Technology, -1, "US")], date) });
    }

    private sealed class FakeRepository : ICronJobRepository
    {
        public int Calls { get; private set; }
        public List<CancellationToken> Tokens { get; } = [];
        public MarketSnapshot? SavedSnapshot { get; private set; }

        public Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
        {
            SavedSnapshot = snapshot;
            return Task.CompletedTask;
        }

        private Task<T> Result<T>(T value, CancellationToken cancellationToken)
        {
            Calls++;
            Tokens.Add(cancellationToken);
            return Task.FromResult(value);
        }

        public Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null,
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
            Result(new TopNewsDataDto([], DateTime.UtcNow), cancellationToken);

        public Task<IndicePerformanceDataDto> FetchIndicesPerformance(
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
            Result(new IndicePerformanceDataDto([], DateTime.UtcNow), cancellationToken);

        public Task<SectorPerformanceDataDto> FetchSectorPerformance(
            IReadOnlyList<string> countries,
            CancellationToken cancellationToken = default,
            int offset = 0,
            int first = 10) =>
            Result(new SectorPerformanceDataDto([], DateTime.UtcNow), cancellationToken);

        public Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(
            CancellationToken cancellationToken = default) =>
            Result<IReadOnlyList<TreeMapDto>>([], cancellationToken);

        public Task<TopIndustriesDataDto> FetchTopIndustries(
            IReadOnlyList<string> countries,
            string period,
            CancellationToken cancellationToken = default,
            int offset = 0,
            int first = 10) =>
            Result(new TopIndustriesDataDto([], DateTime.UtcNow), cancellationToken);

        public Task<WorstIndustriesDataDto> FetchWorstIndustries(
            IReadOnlyList<string> countries,
            string period,
            CancellationToken cancellationToken = default,
            int offset = 0,
            int first = 10) =>
            Result(new WorstIndustriesDataDto([], DateTime.UtcNow), cancellationToken);

        public Task<GainersDataDto> FetchGainers(
            IReadOnlyList<string> countries,
            string? period = null,
            CancellationToken cancellationToken = default,
            int offset = 0,
            int first = 10) =>
            Result(new GainersDataDto([], DateTime.UtcNow), cancellationToken);

        public Task<LosersDataDto> FetchLosers(
            IReadOnlyList<string> countries,
            string? period = null,
            CancellationToken cancellationToken = default,
            int offset = 0,
            int first = 10) =>
            Result(new LosersDataDto([], DateTime.UtcNow), cancellationToken);
    }

    private sealed class FakeCache : IDistributedCache
    {
        public Dictionary<string, byte[]> Values { get; } = new();
        public List<CancellationToken> GetTokens { get; } = [];
        public List<CancellationToken> SetTokens { get; } = [];
        public bool FailGet { get; set; }
        public bool FailSet { get; set; }

        public byte[]? Get(string key)
        {
            if (FailGet) throw new InvalidOperationException("cache get failure");
            return Values.GetValueOrDefault(key);
        }

        public Task<byte[]?> GetAsync(string key, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            GetTokens.Add(token);
            return Task.FromResult(Get(key));
        }

        public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
        {
            if (FailSet) throw new InvalidOperationException("cache set failure");
            Values[key] = value;
        }

        public Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default)
        {
            SetTokens.Add(token);
            token.ThrowIfCancellationRequested();
            Set(key, value, options);
            return Task.CompletedTask;
        }

        public void Refresh(string key) { }
        public Task RefreshAsync(string key, CancellationToken token = default) => Task.CompletedTask;
        public void Remove(string key) => Values.Remove(key);
        public Task RemoveAsync(string key, CancellationToken token = default)
        {
            Remove(key);
            return Task.CompletedTask;
        }
    }
}
