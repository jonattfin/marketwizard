using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface ISentimentRepository
{
    Task SaveAsync(SentimentSnapshotDto snapshot, CancellationToken cancellationToken = default);
    Task<SentimentSnapshotDto?> FetchLatestAsync(CancellationToken cancellationToken = default);
}