using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IEtfRepository
{
    Task<EtfThemeByIdDto?> FetchEtfById(string id, CancellationToken cancellationToken = default);
    Task<EtfThemeDetailDto?> FetchEtfThemeDetail(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EtfThemeDto>> FetchEtfs(CancellationToken cancellationToken = default);
    Task<EtfThemeDtoItems> FetchEtfs(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<EtfByIdItemDto?> FetchEtfFund(string theme, long isin, CancellationToken cancellationToken = default);
}