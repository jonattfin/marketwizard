using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace MarketWizard.Modules.MarketData.Infrastructure.Repositories;

public sealed class CachedCronJobRepository(
    ICronJobRepository inner,
    IDistributedCache cache,
    ILogger<CachedCronJobRepository> logger) : ICronJobRepository
{
    private const string VersionKey = "cronjob:v1:version";
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
        GetOrFetch(nameof(FetchTopNews), [countries, offset, first], token => inner.FetchTopNews(countries, token, offset, first), cancellationToken);

    public Task<IndicePerformanceDataDto> FetchIndicesPerformance(CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
        GetOrFetch(nameof(FetchIndicesPerformance), [offset, first], token => inner.FetchIndicesPerformance(token, offset, first), cancellationToken);

    public async Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await inner.SaveAsync(snapshot, cancellationToken);
        try
        {
            await cache.SetStringAsync(VersionKey, Guid.NewGuid().ToString(), CancellationToken.None);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Failed to update cache version");
            try
            {
                await cache.RemoveAsync(VersionKey, CancellationToken.None);
            }
            catch (Exception removeException) when (removeException is not OperationCanceledException)
            {
                logger.LogWarning(removeException, "Failed to invalidate cache version");
            }
        }
    }

    public Task<SectorPerformanceDataDto> FetchSectorPerformance(IReadOnlyList<string> countries,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
        GetOrFetch(nameof(FetchSectorPerformance), [countries, offset, first], token => inner.FetchSectorPerformance(countries, token, offset, first), cancellationToken);

    public Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(CancellationToken cancellationToken = default) =>
        GetOrFetch(nameof(FetchMapPerformance), [], inner.FetchMapPerformance, cancellationToken);

    public Task<TopIndustriesDataDto> FetchTopIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
        GetOrFetch(nameof(FetchTopIndustries), [countries, period, offset, first], token => inner.FetchTopIndustries(countries, period, token, offset, first), cancellationToken);

    public Task<WorstIndustriesDataDto> FetchWorstIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
        GetOrFetch(nameof(FetchWorstIndustries), [countries, period, offset, first], token => inner.FetchWorstIndustries(countries, period, token, offset, first), cancellationToken);

    public Task<GainersDataDto> FetchGainers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
        GetOrFetch(nameof(FetchGainers), [countries, period, offset, first], token => inner.FetchGainers(countries, period, token, offset, first), cancellationToken);

    public Task<LosersDataDto> FetchLosers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10) =>
        GetOrFetch(nameof(FetchLosers), [countries, period, offset, first], token => inner.FetchLosers(countries, period, token, offset, first), cancellationToken);

    private async Task<T> GetOrFetch<T>(string method, object?[] arguments, Func<CancellationToken, Task<T>> fetch,
        CancellationToken cancellationToken)
    {
        string? key = null;
        try
        {
            var version = await cache.GetStringAsync(VersionKey, cancellationToken);
            if (version is not null)
            {
                key = CacheKey(version, method, arguments);
                var cached = await cache.GetStringAsync(key, cancellationToken);
                if (cached is not null && JsonSerializer.Deserialize<T>(cached) is { } value)
                    return value;
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Failed to read cache for {Method}", method);
        }

        var result = await fetch(cancellationToken);
        if (key is not null)
            await WriteCache(key, method, result, cancellationToken);
        return result;
    }

    private static string CacheKey(string version, string method, object?[] arguments)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(arguments))));
        return $"cronjob:v1:{version}:{method}:{hash}";
    }

    private async Task WriteCache<T>(string key, string method, T result, CancellationToken cancellationToken)
    {
        try
        {
            await cache.SetStringAsync(key, JsonSerializer.Serialize(result), CacheOptions, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Failed to write cache for {Method}", method);
            try
            {
                await cache.RemoveAsync(key, cancellationToken);
            }
            catch (Exception removeException) when (removeException is not OperationCanceledException)
            {
                logger.LogWarning(removeException, "Failed to invalidate cache for {Method}", method);
            }
        }
    }
}