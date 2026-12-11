using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IMarketSnapshotCache
{
    Task SetAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default);
    Task<MarketSnapshot?> GetAsync(CancellationToken cancellationToken = default);
}
