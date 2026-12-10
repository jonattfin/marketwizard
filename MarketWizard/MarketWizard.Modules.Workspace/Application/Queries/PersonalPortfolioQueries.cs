using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Workspace.Application.Queries;

public record GetPortfoliosQuery(Guid UserId) : IRequest<IReadOnlyList<PersonalPortfolioDto>>;
public record GetPortfolioQuery(Guid UserId, Guid Id) : IRequest<PersonalPortfolioDto?>;

public sealed class GetPortfoliosHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<GetPortfoliosQuery, IReadOnlyList<PersonalPortfolioDto>>
{
    public Task<IReadOnlyList<PersonalPortfolioDto>> Handle(GetPortfoliosQuery request, CancellationToken cancellationToken) =>
        repository.FetchPortfolios(request.UserId, cancellationToken);
}

public sealed class GetPortfolioHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<GetPortfolioQuery, PersonalPortfolioDto?>
{
    public Task<PersonalPortfolioDto?> Handle(GetPortfolioQuery request, CancellationToken cancellationToken) =>
        repository.FetchPortfolio(request.UserId, request.Id, cancellationToken);
}