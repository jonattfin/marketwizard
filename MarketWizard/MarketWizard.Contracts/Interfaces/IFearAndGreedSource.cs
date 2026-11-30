using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IFearAndGreedSource
{
    Task<SentimentSnapshotDto> FetchAsync(CancellationToken cancellationToken = default);
}