using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface ICronJobRepository
{
    Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default);
    Task CacheSnapshotAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default);
    Task<MarketSnapshot?> GetCachedSnapshotAsync(CancellationToken cancellationToken = default);
    Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null, CancellationToken cancellationToken = default, int offset = 0, int first = 10);
    Task<IndicePerformanceDataDto> FetchIndicesPerformance(CancellationToken cancellationToken = default, int offset = 0, int first = 10);
    Task<SectorPerformanceDataDto> FetchSectorPerformance(IReadOnlyList<string> countries,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10);
    Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(CancellationToken cancellationToken = default);
    Task<TopIndustriesDataDto> FetchTopIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10);
    Task<WorstIndustriesDataDto> FetchWorstIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10);
    Task<GainersDataDto> FetchGainers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10);
    Task<LosersDataDto> FetchLosers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10);
}