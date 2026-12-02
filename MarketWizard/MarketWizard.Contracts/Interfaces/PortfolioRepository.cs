using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IPortfolioRepository
{
    Task<LazyPortfolioDto?> FetchLazyPortfolioById(int id, CancellationToken cancellationToken = default);
    Task<LazyPortfolioDtoItems> FetchLazyPortfolios(int pageNumber = 1, int pageSize = 5,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LazyPortfolioDto>> FetchAllLazyPortfolios(CancellationToken cancellationToken = default);
}