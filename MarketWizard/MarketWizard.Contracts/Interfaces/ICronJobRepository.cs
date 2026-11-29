using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface ICronJobRepository
{
    Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default);
    Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null, CancellationToken cancellationToken = default);
    Task<IndicePerformanceDataDto> FetchIndicesPerformance(CancellationToken cancellationToken = default);
    Task<SectorPerformanceDataDto> FetchSectorPerformance(IReadOnlyList<string> countries,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(CancellationToken cancellationToken = default);
    Task<TopIndustriesDataDto> FetchTopIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default);
    Task<WorstIndustriesDataDto> FetchWorstIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default);
    Task<GainersDataDto> FetchGainers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default);
    Task<LosersDataDto> FetchLosers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default);
}