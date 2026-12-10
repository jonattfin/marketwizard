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
    public async Task Repository_calls_can_omit_optional_cancellation_tokens_and_other_optional_arguments()
    {
        var inner = new FakeRepository();
        var repository = Create(inner, new FakeCache());

        await repository.FetchTopNews();
        await repository.FetchIndicesPerformance();
        await repository.FetchSectorPerformance(["US"]);
        await repository.FetchMapPerformance();
        await repository.FetchTopIndustries(["US"], "1");
        await repository.FetchWorstIndustries(["US"], "1");
        await repository.FetchGainers(["US"]);
        await repository.FetchLosers(["US"]);

        ICronJobRepository repositoryInterface = repository;
        await repositoryInterface.FetchTopNews();
        await repositoryInterface.FetchIndicesPerformance();
        await repositoryInterface.FetchSectorPerformance(["US"]);
        await repositoryInterface.FetchMapPerformance();
        await repositoryInterface.FetchTopIndustries(["US"], "1");
        await repositoryInterface.FetchWorstIndustries(["US"], "1");
        await repositoryInterface.FetchGainers(["US"]);
        await repositoryInterface.FetchLosers(["US"]);

        Assert.Equal(16, inner.Calls);
        Assert.All(inner.Tokens, token => Assert.Equal(CancellationToken.None, token));

        var mockRepository = new MiscRepository(new MapPerformanceBuilder());
        await mockRepository.FetchTopNews();
        await mockRepository.FetchIndicesPerformance();
        await mockRepository.FetchSectorPerformance(["US"]);
        await mockRepository.FetchMapPerformance();
        await mockRepository.FetchTopIndustries(["US"], "1");
        await mockRepository.FetchWorstIndustries(["US"], "1");
        await mockRepository.FetchGainers(["US"]);
        await mockRepository.FetchLosers(["US"]);

        IMiscRepository mockRepositoryInterface = mockRepository;
        await mockRepositoryInterface.FetchTopNews();
        await mockRepositoryInterface.FetchIndicesPerformance();
        await mockRepositoryInterface.FetchSectorPerformance(["US"]);
        await mockRepositoryInterface.FetchMapPerformance();
        await mockRepositoryInterface.FetchTopIndustries(["US"], "1");
        await mockRepositoryInterface.FetchWorstIndustries(["US"], "1");
        await mockRepositoryInterface.FetchGainers(["US"]);
        await mockRepositoryInterface.FetchLosers(["US"]);
    }

    [Fact]
    public async Task Save_invalidates_all_cached_argument_variants()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());
        await FetchVariants(repository);
        inner.Date = FakeRepository.Timestamp.AddDays(1);
        await repository.SaveAsync(Snapshot());
        await FetchVariants(repository);
        Assert.Equal(20, inner.Calls);
        Assert.Equal(inner.Date, (await repository.FetchTopNews(default)).Date);
        Assert.Equal(inner.Date, (await repository.FetchIndicesPerformance(default)).Date);
        Assert.Equal(20, inner.Calls);
    }

    [Fact]
    public async Task Failed_save_does_not_replace_cached_values()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());
        await FetchVariants(repository);
        inner.Date = FakeRepository.Timestamp.AddDays(1);
        inner.FailSave = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveAsync(Snapshot()));
        await FetchVariants(repository);
        Assert.Equal(10, inner.Calls);
        Assert.Equal(FakeRepository.Timestamp, (await repository.FetchTopNews(default)).Date);
        Assert.Equal(FakeRepository.Timestamp, (await repository.FetchIndicesPerformance(default)).Date);
    }

    [Fact]
    public async Task Failed_version_update_disables_old_cached_values()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());
        await FetchVariants(repository);
        inner.Date = FakeRepository.Timestamp.AddDays(1);
        cache.FailSet = true;
        await repository.SaveAsync(Snapshot());
        Assert.Equal(2, inner.Saves);
        Assert.Equal(inner.Date, (await repository.FetchTopNews(default)).Date);
        Assert.Equal(inner.Date, (await repository.FetchIndicesPerformance(default)).Date);
    }

    [Fact]
    public async Task Every_method_returns_cached_json_on_second_call_with_five_minute_expiration()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        var countries = new[] { "US", "GB" };
        await repository.SaveAsync(Snapshot());

        await AssertCached(() => repository.FetchTopNews(countries, default));
        await AssertCached(() => repository.FetchIndicesPerformance(default));
        await AssertCached(() => repository.FetchSectorPerformance(countries, default));
        await AssertCached(() => repository.FetchMapPerformance(default));
        await AssertCached(() => repository.FetchTopIndustries(countries, "week", default));
        await AssertCached(() => repository.FetchWorstIndustries(countries, "week", default));
        await AssertCached(() => repository.FetchGainers(countries, "week", default));
        await AssertCached(() => repository.FetchLosers(countries, "week", default));

        Assert.Equal(8, inner.Calls);
        Assert.Equal(9, cache.Values.Count);
        Assert.Equal(9, cache.Options.Count);
        Assert.All(cache.Options.Skip(1), options => Assert.Equal(TimeSpan.FromMinutes(5), options.AbsoluteExpirationRelativeToNow));
    }

    [Fact]
    public async Task Keys_distinguish_methods_and_complete_arguments()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());

        await repository.FetchTopNews(null, default);
        await repository.FetchTopNews(Array.Empty<string>(), default);
        await repository.FetchTopNews(new[] { "US", "GB" }, default);
        await repository.FetchTopNews(new[] { "GB", "US" }, default);
        await repository.FetchTopNews(new[] { "US,GB" }, default);
        await repository.FetchGainers(new[] { "US" }, null, default);
        await repository.FetchGainers(new[] { "US" }, "", default);
        await repository.FetchGainers(new[] { "US" }, "week", default);
        await repository.FetchGainers(new[] { "GB" }, "week", default);
        await repository.FetchLosers(new[] { "US" }, "week", default);
        await repository.FetchTopIndustries(new[] { "US" }, "week", default);
        await repository.FetchWorstIndustries(new[] { "US" }, "week", default);

        Assert.Equal(12, inner.Calls);
        Assert.Equal(13, cache.Values.Count);

        await repository.FetchTopNews(new[] { "US", "GB" }, default);
        await repository.FetchGainers(new[] { "US" }, "week", default);
        Assert.Equal(12, inner.Calls);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task Cache_failures_fall_back_to_inner_repository(bool failGet, bool failSet)
    {
        var inner = new FakeRepository();
        var cache = new FakeCache { FailGet = failGet, FailSet = failSet };
        var repository = Create(inner, cache);
        cache.FailSet = false;
        await repository.SaveAsync(Snapshot());
        cache.FailSet = failSet;

        var result = await repository.FetchTopNews(new[] { "US" }, default);

        Assert.Equal(FakeRepository.Timestamp, result.Date);
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public async Task Inner_errors_propagate_and_are_not_cached()
    {
        var inner = new FakeRepository { Fail = true };
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.FetchTopNews(default));
        Assert.Single(cache.Values);
        Assert.Single(cache.Options);
        inner.Fail = false;
        await repository.FetchTopNews(default);
        await repository.FetchTopNews(default);
        Assert.Equal(2, inner.Calls);
        Assert.Equal(2, cache.Values.Count);
    }

    [Fact]
    public async Task Cache_reads_inner_fetch_and_cache_writes_receive_the_request_token()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());
        using var cancellation = new CancellationTokenSource();

        await repository.FetchTopNews(["US"], cancellation.Token);

        Assert.Contains(cancellation.Token, cache.GetTokens);
        Assert.Contains(cancellation.Token, inner.Tokens);
        Assert.Contains(cancellation.Token, cache.SetTokens);
        var calls = inner.Calls;
        await repository.FetchTopNews(["US"], cancellation.Token);
        Assert.Equal(calls, inner.Calls);
        Assert.Contains(cancellation.Token, cache.GetTokens);
    }

    [Fact]
    public async Task Cancellation_on_cache_hit_propagates_without_falling_back_to_inner_repository()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());
        await repository.FetchTopNews(["US"], CancellationToken.None);
        var calls = inner.Calls;
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchTopNews(["US"], cancellation.Token));

        Assert.Equal(calls, inner.Calls);
    }

    [Fact]
    public async Task Cancellation_during_cache_miss_is_forwarded_to_inner_repository()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        await repository.SaveAsync(Snapshot());
        using var cancellation = new CancellationTokenSource();
        cache.CancelSource = cancellation;
        cache.CancelOnGetCount = 2;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchTopNews(["US"], cancellation.Token));

        Assert.Contains(cancellation.Token, inner.Tokens);
    }

    [Fact]
    public async Task Cache_version_invalidation_uses_an_independent_token_after_save()
    {
        var inner = new FakeRepository();
        var cache = new FakeCache();
        var repository = Create(inner, cache);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await repository.SaveAsync(Snapshot(), cancellation.Token);

        Assert.Equal(cancellation.Token, inner.SaveToken);
        Assert.Equal(CancellationToken.None, cache.SetTokens[^1]);
    }

    [Fact]
    public async Task Synchronous_mock_generators_observe_cancellation()
    {
        var repository = new MiscRepository(new MapPerformanceBuilder());
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchTopNews(["US"], cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchIndicesPerformance(cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchSectorPerformance(["US"], cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchWorldEquityAsync(cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchMapPerformance(cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchTopIndustries(["US"], "1", cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchWorstIndustries(["US"], "1", cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchGainers(["US"], "1", cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FetchLosers(["US"], "1", cancellation.Token));

        await Assert.ThrowsAsync<OperationCanceledException>(() => new MapPerformanceBuilder()
            .BuildMapPerformanceAsync(cancellation.Token));
    }

    private static CachedCronJobRepository Create(FakeRepository inner, FakeCache cache) =>
        new(inner, cache, NullLogger<CachedCronJobRepository>.Instance);

    private static MarketSnapshot Snapshot() => new(new([], FakeRepository.Timestamp), new([], FakeRepository.Timestamp),
        new([], FakeRepository.Timestamp), [], [], [], [], []);

    private static async Task FetchVariants(ICronJobRepository repository)
    {
        await repository.FetchTopNews(default);
        await repository.FetchTopNews(["US"], default);
        await repository.FetchIndicesPerformance(default);
        await repository.FetchSectorPerformance(["US"], default);
        await repository.FetchMapPerformance(default);
        await repository.FetchTopIndustries(["US"], "1", default);
        await repository.FetchWorstIndustries(["US"], "1", default);
        await repository.FetchGainers(["US"], "1", default);
        await repository.FetchGainers(["GB"], "2", default);
        await repository.FetchLosers(["US"], "1", default);
    }

    private static async Task AssertCached<T>(Func<Task<T>> fetch)
    {
        var first = await fetch();
        var second = await fetch();
        Assert.Equal(JsonSerializer.Serialize(first), JsonSerializer.Serialize(second));
    }

    private sealed class FakeRepository : ICronJobRepository
    {
        public static readonly DateTime Timestamp = new(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        public int Calls { get; private set; }
        public DateTime Date { get; set; } = Timestamp;
        public bool Fail { get; set; }
        public bool FailSave { get; set; }
        public int Saves { get; private set; }
        public CancellationToken SaveToken { get; private set; }
        public List<CancellationToken> Tokens { get; } = [];
        public Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
        {
            if (FailSave) throw new InvalidOperationException("save failure");
            SaveToken = cancellationToken;
            Saves++;
            return Task.CompletedTask;
        }

        private Task<T> Result<T>(T value, CancellationToken cancellationToken)
        {
            Calls++;
            Tokens.Add(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (Fail) throw new InvalidOperationException("inner failure");
            return Task.FromResult(value);
        }

        public Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null,
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) => Result(new TopNewsDataDto([], Date), cancellationToken);
        public Task<IndicePerformanceDataDto> FetchIndicesPerformance(CancellationToken cancellationToken = default, int offset = 0, int first = 10) => Result(new IndicePerformanceDataDto([], Date), cancellationToken);
        public Task<SectorPerformanceDataDto> FetchSectorPerformance(IReadOnlyList<string> countries,
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) => Result(new SectorPerformanceDataDto([], Timestamp), cancellationToken);
        public Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(CancellationToken cancellationToken = default) => Result<IReadOnlyList<TreeMapDto>>([new TreeMapDto(default, [])], cancellationToken);
        public Task<TopIndustriesDataDto> FetchTopIndustries(IReadOnlyList<string> countries, string period,
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) => Result(new TopIndustriesDataDto([], Timestamp), cancellationToken);
        public Task<WorstIndustriesDataDto> FetchWorstIndustries(IReadOnlyList<string> countries, string period,
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) => Result(new WorstIndustriesDataDto([], Timestamp), cancellationToken);
        public Task<GainersDataDto> FetchGainers(IReadOnlyList<string> countries, string? period = null,
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) => Result(new GainersDataDto([], Timestamp), cancellationToken);
        public Task<LosersDataDto> FetchLosers(IReadOnlyList<string> countries, string? period = null,
            CancellationToken cancellationToken = default, int offset = 0, int first = 10) => Result(new LosersDataDto([], Timestamp), cancellationToken);
    }


    private sealed class FakeCache : IDistributedCache
    {
        public Dictionary<string, byte[]> Values { get; } = new();
        public List<DistributedCacheEntryOptions> Options { get; } = new();
        public List<CancellationToken> GetTokens { get; } = [];
        public List<CancellationToken> SetTokens { get; } = [];
        public CancellationTokenSource? CancelSource { get; set; }
        public int CancelOnGetCount { get; set; } = int.MaxValue;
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
            var value = Get(key);
            if (GetTokens.Count == CancelOnGetCount) CancelSource?.Cancel();
            return Task.FromResult(value);
        }

        public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
        {
            if (FailSet) throw new InvalidOperationException("cache set failure");
            Values[key] = value;
            Options.Add(options);
        }

        public Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default)
        {
            SetTokens.Add(token);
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