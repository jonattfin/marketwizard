using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Catalog.Application.Queries;

public record GetLazyPortfoliosQuery(int PageNumber = 1, int PageSize = 5) : IRequest<LazyPortfolioDtoItems>;
public record GetLazyPortfolioByIdQuery(int Id) : IRequest<LazyPortfolioDto?>;
public record GetEtfsQuery : IRequest<IReadOnlyList<EtfThemeDto>>;
public record GetEtfPageQuery(int PageNumber = 1, int PageSize = 10) : IRequest<EtfThemeDtoItems>;
public record GetEtfByIdQuery(string Id) : IRequest<EtfThemeByIdDto?>;
public record GetEtfThemeDetailQuery(string Id) : IRequest<EtfThemeDetailDto?>;
public record GetEtfFundQuery(string Theme, long Isin) : IRequest<EtfByIdItemDto?>;
public record GetStocksQuery(int PageNumber = 1, int PageSize = 10, string? Search = null) : IRequest<StockDtoItems>;
public record GetStockQuery(string Symbol) : IRequest<StockDto?>;

public class GetLazyPortfoliosHandler(IPortfolioRepository repository) : IRequestHandler<GetLazyPortfoliosQuery, LazyPortfolioDtoItems>
{
    public Task<LazyPortfolioDtoItems> Handle(GetLazyPortfoliosQuery request, CancellationToken cancellationToken) =>
        repository.FetchLazyPortfolios(request.PageNumber, request.PageSize, cancellationToken);
}

public class GetLazyPortfolioByIdHandler(IPortfolioRepository repository) : IRequestHandler<GetLazyPortfolioByIdQuery, LazyPortfolioDto?>
{
    public Task<LazyPortfolioDto?> Handle(GetLazyPortfolioByIdQuery request, CancellationToken cancellationToken) => repository.FetchLazyPortfolioById(request.Id, cancellationToken);
}

public class GetEtfsHandler(IEtfRepository repository) : IRequestHandler<GetEtfsQuery, IReadOnlyList<EtfThemeDto>>
{
    public Task<IReadOnlyList<EtfThemeDto>> Handle(GetEtfsQuery request, CancellationToken cancellationToken) => repository.FetchEtfs(cancellationToken);
}

public class GetEtfPageHandler(IEtfRepository repository) : IRequestHandler<GetEtfPageQuery, EtfThemeDtoItems>
{
    public Task<EtfThemeDtoItems> Handle(GetEtfPageQuery request, CancellationToken cancellationToken) =>
        repository.FetchEtfs(request.PageNumber, request.PageSize, cancellationToken);
}

public class GetEtfByIdHandler(IEtfRepository repository) : IRequestHandler<GetEtfByIdQuery, EtfThemeByIdDto?>
{
    public Task<EtfThemeByIdDto?> Handle(GetEtfByIdQuery request, CancellationToken cancellationToken) => repository.FetchEtfById(request.Id, cancellationToken);
}

public class GetEtfThemeDetailHandler(IEtfRepository repository) : IRequestHandler<GetEtfThemeDetailQuery, EtfThemeDetailDto?>
{
    public Task<EtfThemeDetailDto?> Handle(GetEtfThemeDetailQuery request, CancellationToken cancellationToken) =>
        repository.FetchEtfThemeDetail(request.Id, cancellationToken);
}

public class GetEtfFundHandler(IEtfRepository repository) : IRequestHandler<GetEtfFundQuery, EtfByIdItemDto?>
{
    public Task<EtfByIdItemDto?> Handle(GetEtfFundQuery request, CancellationToken cancellationToken) =>
        repository.FetchEtfFund(request.Theme, request.Isin, cancellationToken);
}

public class GetStocksHandler(IStockRepository repository) : IRequestHandler<GetStocksQuery, StockDtoItems>
{
    public Task<StockDtoItems> Handle(GetStocksQuery request, CancellationToken cancellationToken) =>
        repository.FetchStocks(request.PageNumber, request.PageSize, request.Search, cancellationToken);
}

public class GetStockHandler(IStockRepository repository) : IRequestHandler<GetStockQuery, StockDto?>
{
    public Task<StockDto?> Handle(GetStockQuery request, CancellationToken cancellationToken) =>
        repository.FetchStock(request.Symbol, cancellationToken);
}