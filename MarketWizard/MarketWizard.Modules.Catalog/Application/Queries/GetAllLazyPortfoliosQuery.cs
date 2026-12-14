using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Catalog.Application.Queries;

public record GetAllLazyPortfoliosQuery : IRequest<IReadOnlyList<LazyPortfolioDto>>;

public class GetAllLazyPortfoliosHandler(MarketWizardContext db)
    : IRequestHandler<GetAllLazyPortfoliosQuery, IReadOnlyList<LazyPortfolioDto>>
{
    public async Task<IReadOnlyList<LazyPortfolioDto>> Handle(GetAllLazyPortfoliosQuery request, CancellationToken cancellationToken)
    {
        var portfolios = await db.LazyPortfolios.AsNoTracking().Include(x => x.Items)
            .OrderBy(x => x.Id).ToArrayAsync(cancellationToken);
        return portfolios.Select(CatalogMappings.ToLazyPortfolio).ToArray();
    }
}