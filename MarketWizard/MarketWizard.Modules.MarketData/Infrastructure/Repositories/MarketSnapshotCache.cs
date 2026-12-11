using System.Text.Json;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace MarketWizard.Modules.MarketData.Infrastructure.Repositories;

public sealed class MarketSnapshotCache(
    IDistributedCache cache,
    ILogger<MarketSnapshotCache> logger) : IMarketSnapshotCache
{
    private const string LiveSnapshotKey = "market:data:live";

    public async Task SetAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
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

    public async Task<MarketSnapshot?> GetAsync(CancellationToken cancellationToken = default)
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
