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
    private const string LiveSnapshotKey = "market:data:live";

    public async Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot is null
            ? await inner.FetchTopNews(countries, cancellationToken, offset, first)
            : MarketSnapshotReader.TopNews(snapshot, countries, offset, first);
    }

    public async Task<IndicePerformanceDataDto> FetchIndicesPerformance(
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot is null
            ? await inner.FetchIndicesPerformance(cancellationToken, offset, first)
            : MarketSnapshotReader.Indices(snapshot, offset, first);
    }

    public async Task<SectorPerformanceDataDto> FetchSectorPerformance(
        IReadOnlyList<string> countries,
        CancellationToken cancellationToken = default,
        int offset = 0,
        int first = 10)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot is null
            ? await inner.FetchSectorPerformance(countries, cancellationToken, offset, first)
            : MarketSnapshotReader.Sectors(snapshot, countries, offset, first);
    }

    public async Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(
        CancellationToken cancellationToken = default)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot?.MapPerformance ?? await inner.FetchMapPerformance(cancellationToken);
    }

    public async Task<TopIndustriesDataDto> FetchTopIndustries(
        IReadOnlyList<string> countries,
        string period,
        CancellationToken cancellationToken = default,
        int offset = 0,
        int first = 10)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot is null
            ? await inner.FetchTopIndustries(countries, period, cancellationToken, offset, first)
            : MarketSnapshotReader.TopIndustries(snapshot, countries, period, offset, first);
    }

    public async Task<WorstIndustriesDataDto> FetchWorstIndustries(
        IReadOnlyList<string> countries,
        string period,
        CancellationToken cancellationToken = default,
        int offset = 0,
        int first = 10)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot is null
            ? await inner.FetchWorstIndustries(countries, period, cancellationToken, offset, first)
            : MarketSnapshotReader.WorstIndustries(snapshot, countries, period, offset, first);
    }

    public async Task<GainersDataDto> FetchGainers(
        IReadOnlyList<string> countries,
        string? period = null,
        CancellationToken cancellationToken = default,
        int offset = 0,
        int first = 10)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot is null
            ? await inner.FetchGainers(countries, period, cancellationToken, offset, first)
            : MarketSnapshotReader.Gainers(snapshot, countries, period, offset, first);
    }

    public async Task<LosersDataDto> FetchLosers(
        IReadOnlyList<string> countries,
        string? period = null,
        CancellationToken cancellationToken = default,
        int offset = 0,
        int first = 10)
    {
        var snapshot = await GetCachedSnapshotAsync(cancellationToken);
        return snapshot is null
            ? await inner.FetchLosers(countries, period, cancellationToken, offset, first)
            : MarketSnapshotReader.Losers(snapshot, countries, period, offset, first);
    }

    public Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default) =>
        inner.SaveAsync(snapshot, cancellationToken);

    public async Task CacheSnapshotAsync(
        MarketSnapshot snapshot,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await cache.SetStringAsync(
                LiveSnapshotKey,
                JsonSerializer.Serialize(snapshot),
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Failed to cache live market snapshot");
        }
    }

    public async Task<MarketSnapshot?> GetCachedSnapshotAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var json = await cache.GetStringAsync(LiveSnapshotKey, cancellationToken);
            return json is null ? null : JsonSerializer.Deserialize<MarketSnapshot>(json);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Failed to read live market snapshot");
            return null;
        }
    }
}
