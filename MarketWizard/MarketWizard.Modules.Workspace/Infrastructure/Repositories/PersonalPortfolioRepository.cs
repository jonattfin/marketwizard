using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Workspace.Infrastructure.Repositories;

public sealed class PersonalPortfolioRepository(MarketWizardContext db) : IPersonalPortfolioRepository
{
    public async Task<IReadOnlyList<PersonalPortfolioSummaryDto>> FetchPortfolios(
        Guid userId, CancellationToken cancellationToken = default) =>
        await db.PersonalPortfolios.AsNoTracking()
            .Where(portfolio => portfolio.UserId == userId)
            .OrderBy(portfolio => portfolio.CreatedAt)
            .ThenBy(portfolio => portfolio.Id)
            .Select(portfolio => new PersonalPortfolioSummaryDto(portfolio.Id, portfolio.Name))
            .ToArrayAsync(cancellationToken);

    public async Task<PersonalPortfolioCountsDto> FetchSummary(
        Guid userId, CancellationToken cancellationToken = default)
    {
        var portfolios = db.PersonalPortfolios.Where(portfolio => portfolio.UserId == userId);
        var portfolioCount = await portfolios.CountAsync(cancellationToken);
        var purchaseCount = await db.PortfolioEtfPurchases
            .Where(purchase => purchase.Portfolio.UserId == userId)
            .CountAsync(cancellationToken);
        return new PersonalPortfolioCountsDto(portfolioCount, purchaseCount);
    }

    public async Task<PersonalPortfolioDto?> FetchPortfolio(
        Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var portfolio = await db.PersonalPortfolios.AsNoTracking()
            .Where(item => item.Id == id && item.UserId == userId)
            .Include(item => item.Purchases)
            .ThenInclude(purchase => purchase.EtfFund)
            .Include(item => item.StockPurchases)
            .ThenInclude(purchase => purchase.Stock)
            .SingleOrDefaultAsync(cancellationToken);
        return portfolio is null ? null : ToDto(portfolio);
    }

    public async Task<PersonalPortfolioDto> CreatePortfolio(
        Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var portfolio = new PersonalPortfolio { UserId = userId, Name = name };
        db.PersonalPortfolios.Add(portfolio);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(portfolio);
    }

    public async Task<PersonalPortfolioDto?> UpdatePortfolio(
        Guid userId, Guid id, string name, CancellationToken cancellationToken = default)
    {
        var portfolio = await db.PersonalPortfolios
            .Include(item => item.Purchases)
            .ThenInclude(purchase => purchase.EtfFund)
            .Include(item => item.StockPurchases)
            .ThenInclude(purchase => purchase.Stock)
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);
        if (portfolio is null)
            return null;

        portfolio.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(portfolio);
    }

    public async Task<bool> DeletePortfolio(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var portfolio = await db.PersonalPortfolios.SingleOrDefaultAsync(
            item => item.Id == id && item.UserId == userId, cancellationToken);
        if (portfolio is null)
            return false;

        db.PersonalPortfolios.Remove(portfolio);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<AddPortfolioPurchaseResult> AddEtfPurchase(
        Guid userId,
        Guid portfolioId,
        string theme,
        long isin,
        decimal pricePerShare,
        decimal shares,
        CancellationToken cancellationToken = default)
    {
        var portfolio = await db.PersonalPortfolios.SingleOrDefaultAsync(
            item => item.Id == portfolioId && item.UserId == userId, cancellationToken);
        if (portfolio is null)
            return new AddPortfolioPurchaseResult(AddPortfolioPurchaseStatus.PortfolioNotFound);

        var fund = await db.EtfFunds.AsNoTracking()
            .Where(item => item.Isin == isin && item.EtfTheme.Theme == theme)
            .Select(item => new { item.EtfThemeId, item.Isin, item.Name })
            .SingleOrDefaultAsync(cancellationToken);
        if (fund is null)
            return new AddPortfolioPurchaseResult(AddPortfolioPurchaseStatus.EtfNotFound);

        var duplicate = await db.PortfolioEtfPurchases.AnyAsync(
            item => item.PortfolioId == portfolio.Id &&
                    item.EtfThemeId == fund.EtfThemeId &&
                    item.Isin == fund.Isin,
            cancellationToken);
        if (duplicate)
            return new AddPortfolioPurchaseResult(
                AddPortfolioPurchaseStatus.AlreadyExists);

        var purchase = new PortfolioEtfPurchase
        {
            PortfolioId = portfolio.Id,
            EtfThemeId = fund.EtfThemeId,
            Isin = fund.Isin,
            PricePerShare = pricePerShare,
            Shares = shares
        };
        db.PortfolioEtfPurchases.Add(purchase);
        await db.SaveChangesAsync(cancellationToken);
        return new AddPortfolioPurchaseResult(AddPortfolioPurchaseStatus.Added,
            new PortfolioEtfPurchaseDto(
                purchase.Id, fund.Isin, fund.Name, fund.EtfThemeId, purchase.PricePerShare, purchase.Shares));
    }

    public async Task<bool> RemovePortfolioPurchase(
        Guid userId, Guid portfolioId, Guid purchaseId, CancellationToken cancellationToken = default)
    {
        var purchase = await db.PortfolioEtfPurchases.SingleOrDefaultAsync(
            item => item.Id == purchaseId && item.PortfolioId == portfolioId && item.Portfolio.UserId == userId,
            cancellationToken);
        if (purchase is null)
            return false;

        db.PortfolioEtfPurchases.Remove(purchase);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static PersonalPortfolioDto ToDto(PersonalPortfolio portfolio) => new(
        portfolio.Id,
        portfolio.Name,
        portfolio.Purchases.OrderBy(purchase => purchase.CreatedAt).ThenBy(purchase => purchase.Id)
            .Select(purchase => new PortfolioEtfPurchaseDto(
                purchase.Id, purchase.Isin, purchase.EtfFund.Name, purchase.EtfThemeId,
                purchase.PricePerShare, purchase.Shares))
            .ToArray(),
        portfolio.StockPurchases.OrderBy(purchase => purchase.CreatedAt).ThenBy(purchase => purchase.Id)
            .Select(purchase => new PortfolioStockPurchaseDto(
                purchase.Id, purchase.StockSymbol, purchase.Stock.Name,
                purchase.PricePerShare, purchase.Shares))
            .ToArray());
}