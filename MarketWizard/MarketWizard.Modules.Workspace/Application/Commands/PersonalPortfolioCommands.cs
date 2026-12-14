using MarketWizard.Contracts.Exceptions;
using MarketWizard.Contracts.Models;
using MarketWizard.Modules.Workspace.Application;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Workspace.Application.Commands;

public record CreatePortfolioCommand(Guid UserId, string? Name) : IRequest<PersonalPortfolioDto>;
public record UpdatePortfolioCommand(Guid UserId, Guid Id, string? Name) : IRequest<PersonalPortfolioDto>;
public record DeletePortfolioCommand(Guid UserId, Guid Id) : IRequest<bool>;
public record AddEtfPurchaseCommand(
    Guid UserId,
    Guid PortfolioId,
    string? Theme,
    long Isin,
    decimal PricePerShare,
    decimal Shares) : IRequest<PortfolioEtfPurchaseDto>;
public record RemovePortfolioPurchaseCommand(Guid UserId, Guid PortfolioId, Guid PurchaseId) : IRequest<bool>;

public sealed class CreatePortfolioHandler(MarketWizardContext db)
    : IRequestHandler<CreatePortfolioCommand, PersonalPortfolioDto>
{
    public async Task<PersonalPortfolioDto> Handle(CreatePortfolioCommand request, CancellationToken cancellationToken)
    {
        var portfolio = new PersonalPortfolio { UserId = request.UserId, Name = PersonalPortfolioCommandValidation.NormalizeName(request.Name) };
        db.PersonalPortfolios.Add(portfolio);
        await db.SaveChangesAsync(cancellationToken);
        return new PersonalPortfolioDto(portfolio.Id, portfolio.Name, [], []);
    }
}

public sealed class UpdatePortfolioHandler(MarketWizardContext db)
    : IRequestHandler<UpdatePortfolioCommand, PersonalPortfolioDto>
{
    public async Task<PersonalPortfolioDto> Handle(UpdatePortfolioCommand request, CancellationToken cancellationToken)
    {
        var name = PersonalPortfolioCommandValidation.NormalizeName(request.Name);
        var portfolio = await db.PersonalPortfolios.Include(x => x.Purchases).ThenInclude(x => x.EtfFund)
            .Include(x => x.StockPurchases).ThenInclude(x => x.Stock)
            .SingleOrDefaultAsync(x => x.Id == request.Id && x.UserId == request.UserId, cancellationToken);
        if (portfolio is null) throw PersonalPortfolioCommandValidation.PortfolioNotFound();
        portfolio.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return WorkspaceMappings.ToPortfolio(portfolio);
    }
}

public sealed class DeletePortfolioHandler(MarketWizardContext db)
    : IRequestHandler<DeletePortfolioCommand, bool>
{
    public async Task<bool> Handle(DeletePortfolioCommand request, CancellationToken cancellationToken)
    {
        var portfolio = await db.PersonalPortfolios.SingleOrDefaultAsync(x => x.Id == request.Id && x.UserId == request.UserId, cancellationToken);
        if (portfolio is null) throw PersonalPortfolioCommandValidation.PortfolioNotFound();
        db.PersonalPortfolios.Remove(portfolio);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed class AddEtfPurchaseHandler(MarketWizardContext db)
    : IRequestHandler<AddEtfPurchaseCommand, PortfolioEtfPurchaseDto>
{
    public async Task<PortfolioEtfPurchaseDto> Handle(AddEtfPurchaseCommand request, CancellationToken cancellationToken)
    {
        var portfolio = await db.PersonalPortfolios.SingleOrDefaultAsync(x => x.Id == request.PortfolioId && x.UserId == request.UserId, cancellationToken);
        if (portfolio is null) throw PersonalPortfolioCommandValidation.PortfolioNotFound();
        var fund = await db.EtfFunds.AsNoTracking().Where(x => x.Isin == request.Isin && x.EtfTheme.Theme == request.Theme)
            .Select(x => new { x.EtfThemeId, x.Isin, x.Name }).SingleOrDefaultAsync(cancellationToken);
        if (fund is null) throw new ApplicationErrorException("The ETF was not found in this theme.", "NOT_FOUND");
        if (await db.PortfolioEtfPurchases.AnyAsync(x => x.PortfolioId == portfolio.Id && x.EtfThemeId == fund.EtfThemeId && x.Isin == fund.Isin, cancellationToken))
            throw new ApplicationErrorException("This ETF is already in the portfolio.", "ALREADY_EXISTS");
        var purchase = new PortfolioEtfPurchase
        {
            PortfolioId = portfolio.Id,
            EtfThemeId = fund.EtfThemeId,
            Isin = fund.Isin,
            PricePerShare = request.PricePerShare,
            Shares = request.Shares
        };
        db.PortfolioEtfPurchases.Add(purchase);
        await db.SaveChangesAsync(cancellationToken);
        return new PortfolioEtfPurchaseDto(purchase.Id, fund.Isin, fund.Name, fund.EtfThemeId, purchase.PricePerShare, purchase.Shares);
    }
}

public sealed class RemovePortfolioPurchaseHandler(MarketWizardContext db)
    : IRequestHandler<RemovePortfolioPurchaseCommand, bool>
{
    public async Task<bool> Handle(RemovePortfolioPurchaseCommand request, CancellationToken cancellationToken)
    {
        var purchase = await db.PortfolioEtfPurchases.SingleOrDefaultAsync(x =>
            x.Id == request.PurchaseId && x.PortfolioId == request.PortfolioId && x.Portfolio.UserId == request.UserId, cancellationToken);
        if (purchase is null) throw new ApplicationErrorException("The portfolio purchase was not found.", "NOT_FOUND");
        db.PortfolioEtfPurchases.Remove(purchase);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

internal static class PersonalPortfolioCommandValidation
{
    public const decimal MaximumStoredValue = 999999999999.999999m;

    public static string NormalizeName(string? name)
        => name?.Trim() ?? string.Empty;

    public static ApplicationErrorException PortfolioNotFound() =>
        new("The portfolio was not found.", "NOT_FOUND");
}