using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IPersonalPortfolioRepository
{
    Task<IReadOnlyList<PersonalPortfolioSummaryDto>> FetchPortfolios(Guid userId, CancellationToken cancellationToken = default);
    Task<PersonalPortfolioCountsDto> FetchSummary(Guid userId, CancellationToken cancellationToken = default);
    Task<PersonalPortfolioDto?> FetchPortfolio(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<PersonalPortfolioDto> CreatePortfolio(Guid userId, string name, CancellationToken cancellationToken = default);
    Task<PersonalPortfolioDto?> UpdatePortfolio(Guid userId, Guid id, string name, CancellationToken cancellationToken = default);
    Task<bool> DeletePortfolio(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<AddPortfolioPurchaseResult> AddEtfPurchase(Guid userId, Guid portfolioId, string theme, long isin,
        decimal pricePerShare, decimal shares, CancellationToken cancellationToken = default);
    Task<bool> RemovePortfolioPurchase(Guid userId, Guid portfolioId, Guid purchaseId,
        CancellationToken cancellationToken = default);
}