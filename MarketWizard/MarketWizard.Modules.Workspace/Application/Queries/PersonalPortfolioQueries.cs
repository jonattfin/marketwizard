using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Workspace.Application.Queries;

public record GetPortfoliosQuery(Guid UserId) : IRequest<IReadOnlyList<PersonalPortfolioSummaryDto>>;
public record GetPortfolioQuery(Guid UserId, Guid Id) : IRequest<PersonalPortfolioDto?>;
public record GetPersonalOverviewSummaryQuery(Guid UserId) : IRequest<PersonalOverviewSummaryDto>;

public sealed class GetPortfoliosHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<GetPortfoliosQuery, IReadOnlyList<PersonalPortfolioSummaryDto>>
{
    public Task<IReadOnlyList<PersonalPortfolioSummaryDto>> Handle(GetPortfoliosQuery request, CancellationToken cancellationToken) =>
        repository.FetchPortfolios(request.UserId, cancellationToken);
}

public sealed class GetPortfolioHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<GetPortfolioQuery, PersonalPortfolioDto?>
{
    public Task<PersonalPortfolioDto?> Handle(GetPortfolioQuery request, CancellationToken cancellationToken) =>
        repository.FetchPortfolio(request.UserId, request.Id, cancellationToken);
}

public sealed class GetPersonalOverviewSummaryHandler(
    IWatchlistRepository watchlistRepository,
    IPersonalPortfolioRepository portfolioRepository)
    : IRequestHandler<GetPersonalOverviewSummaryQuery, PersonalOverviewSummaryDto>
{
    public async Task<PersonalOverviewSummaryDto> Handle(
        GetPersonalOverviewSummaryQuery request, CancellationToken cancellationToken)
    {
        var watchlists = await watchlistRepository.FetchSummary(request.UserId, cancellationToken);
        var portfolios = await portfolioRepository.FetchSummary(request.UserId, cancellationToken);
        return new PersonalOverviewSummaryDto(
            watchlists.WatchlistCount,
            watchlists.ItemCount,
            portfolios.PortfolioCount,
            portfolios.PurchaseCount);
    }
}