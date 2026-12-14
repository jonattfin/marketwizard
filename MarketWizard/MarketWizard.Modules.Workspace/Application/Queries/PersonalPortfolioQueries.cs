using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Workspace.Application.Queries;

public record GetPortfoliosQuery(Guid UserId) : IRequest<IReadOnlyList<PersonalPortfolioSummaryDto>>;
public record GetPortfolioQuery(Guid UserId, Guid Id) : IRequest<PersonalPortfolioDto?>;
public record GetPersonalOverviewSummaryQuery(Guid UserId) : IRequest<PersonalOverviewSummaryDto>;

public sealed class GetPortfoliosHandler(MarketWizardContext db)
    : IRequestHandler<GetPortfoliosQuery, IReadOnlyList<PersonalPortfolioSummaryDto>>
{
    public async Task<IReadOnlyList<PersonalPortfolioSummaryDto>> Handle(GetPortfoliosQuery request, CancellationToken cancellationToken)
    {
        var items = await db.PersonalPortfolios.AsNoTracking().Where(x => x.UserId == request.UserId)
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new PersonalPortfolioSummaryDto(x.Id, x.Name)).ToArrayAsync(cancellationToken);
        return items;
    }
}

public sealed class GetPortfolioHandler(MarketWizardContext db)
    : IRequestHandler<GetPortfolioQuery, PersonalPortfolioDto?>
{
    public async Task<PersonalPortfolioDto?> Handle(GetPortfolioQuery request, CancellationToken cancellationToken)
    {
        var portfolio = await db.PersonalPortfolios.AsNoTracking().Where(x => x.Id == request.Id && x.UserId == request.UserId)
            .Include(x => x.Purchases).ThenInclude(x => x.EtfFund)
            .Include(x => x.StockPurchases).ThenInclude(x => x.Stock)
            .SingleOrDefaultAsync(cancellationToken);
        return portfolio is null ? null : WorkspaceMappings.ToPortfolio(portfolio);
    }
}

public sealed class GetPersonalOverviewSummaryHandler(
    MarketWizardContext db)
    : IRequestHandler<GetPersonalOverviewSummaryQuery, PersonalOverviewSummaryDto>
{
    public async Task<PersonalOverviewSummaryDto> Handle(
        GetPersonalOverviewSummaryQuery request, CancellationToken cancellationToken)
    {
        var watchlistCount = await db.Watchlists.CountAsync(x => x.UserId == request.UserId, cancellationToken);
        var watchlistItemCount =
            await db.WatchlistEtfs.CountAsync(x => x.Watchlist.UserId == request.UserId, cancellationToken)
            + await db.WatchlistStocks.CountAsync(x => x.Watchlist.UserId == request.UserId, cancellationToken)
            + await db.WatchlistLazyPortfolios.CountAsync(x => x.Watchlist.UserId == request.UserId, cancellationToken);
        var portfolioCount = await db.PersonalPortfolios.CountAsync(x => x.UserId == request.UserId, cancellationToken);
        var purchaseCount = await db.PortfolioEtfPurchases.CountAsync(x => x.Portfolio.UserId == request.UserId, cancellationToken);
        return new PersonalOverviewSummaryDto(
            watchlistCount,
            watchlistItemCount,
            portfolioCount,
            purchaseCount);
    }
}