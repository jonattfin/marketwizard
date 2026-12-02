using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Catalog.Application.Queries;

public record GetAllLazyPortfoliosQuery : IRequest<IReadOnlyList<LazyPortfolioDto>>;

public class GetAllLazyPortfoliosHandler(IPortfolioRepository repository)
    : IRequestHandler<GetAllLazyPortfoliosQuery, IReadOnlyList<LazyPortfolioDto>>
{
    public Task<IReadOnlyList<LazyPortfolioDto>> Handle(GetAllLazyPortfoliosQuery request, CancellationToken cancellationToken) =>
        repository.FetchAllLazyPortfolios(cancellationToken);
}