using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Application.Queries;

public record GetIndicesQuery : IRequest<IndicePerformanceDataDto>;
public record GetTopNewsQuery(string[] Countries) : IRequest<TopNewsDataDto>;
public record GetGainersQuery(string[] Countries, string Period) : IRequest<GainersDataDto>;
public record GetLosersQuery(string[] Countries, string Period) : IRequest<LosersDataDto>;
public record GetTopIndustriesQuery(string[] Countries, string Period) : IRequest<TopIndustriesDataDto>;
public record GetWorstIndustriesQuery(string[] Countries, string Period) : IRequest<WorstIndustriesDataDto>;
public record GetSectorPerformanceQuery(string[] Countries) : IRequest<SectorPerformanceDataDto>;
public record GetMapPerformanceQuery : IRequest<IReadOnlyList<TreeMapDto>>;
public record GetLazyPortfoliosQuery(int PageNumber = 1, int PageSize = 5) : IRequest<LazyPortfolioDtoItems>;
public record GetLazyPortfolioByIdQuery(int Id) : IRequest<LazyPortfolioDto?>;
public record GetEtfsQuery : IRequest<IReadOnlyList<EtfThemeDto>>;
public record GetEtfPageQuery(int PageNumber = 1, int PageSize = 10) : IRequest<EtfThemeDtoItems>;
public record GetEtfByIdQuery(string Id) : IRequest<EtfThemeByIdDto?>;
public record GetWatchlistsQuery(Guid UserId) : IRequest<IReadOnlyList<WatchListDto>>;
public record GetWatchlistQuery(Guid UserId, Guid Id) : IRequest<WatchListDto?>;

public class GetIndicesHandler(ICronJobRepository repository) : IRequestHandler<GetIndicesQuery, IndicePerformanceDataDto>
{
    public Task<IndicePerformanceDataDto> Handle(GetIndicesQuery request, CancellationToken cancellationToken) => repository.FetchIndicesPerformance(cancellationToken);
}

public class GetTopNewsHandler(ICronJobRepository repository) : IRequestHandler<GetTopNewsQuery, TopNewsDataDto>
{
    public Task<TopNewsDataDto> Handle(GetTopNewsQuery request, CancellationToken cancellationToken) => repository.FetchTopNews(request.Countries, cancellationToken);
}

public class GetGainersHandler(ICronJobRepository repository) : IRequestHandler<GetGainersQuery, GainersDataDto>
{
    public Task<GainersDataDto> Handle(GetGainersQuery request, CancellationToken cancellationToken) => repository.FetchGainers(request.Countries, request.Period, cancellationToken);
}

public class GetLosersHandler(ICronJobRepository repository) : IRequestHandler<GetLosersQuery, LosersDataDto>
{
    public Task<LosersDataDto> Handle(GetLosersQuery request, CancellationToken cancellationToken) => repository.FetchLosers(request.Countries, request.Period, cancellationToken);
}

public class GetTopIndustriesHandler(ICronJobRepository repository) : IRequestHandler<GetTopIndustriesQuery, TopIndustriesDataDto>
{
    public Task<TopIndustriesDataDto> Handle(GetTopIndustriesQuery request, CancellationToken cancellationToken) => repository.FetchTopIndustries(request.Countries, request.Period, cancellationToken);
}

public class GetWorstIndustriesHandler(ICronJobRepository repository) : IRequestHandler<GetWorstIndustriesQuery, WorstIndustriesDataDto>
{
    public Task<WorstIndustriesDataDto> Handle(GetWorstIndustriesQuery request, CancellationToken cancellationToken) => repository.FetchWorstIndustries(request.Countries, request.Period, cancellationToken);
}

public class GetSectorPerformanceHandler(ICronJobRepository repository) : IRequestHandler<GetSectorPerformanceQuery, SectorPerformanceDataDto>
{
    public Task<SectorPerformanceDataDto> Handle(GetSectorPerformanceQuery request, CancellationToken cancellationToken) => repository.FetchSectorPerformance(request.Countries, cancellationToken);
}

public class GetMapPerformanceHandler(ICronJobRepository repository) : IRequestHandler<GetMapPerformanceQuery, IReadOnlyList<TreeMapDto>>
{
    public Task<IReadOnlyList<TreeMapDto>> Handle(GetMapPerformanceQuery request, CancellationToken cancellationToken) => repository.FetchMapPerformance(cancellationToken);
}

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

public class GetWatchlistsHandler(IWatchlistRepository repository) : IRequestHandler<GetWatchlistsQuery, IReadOnlyList<WatchListDto>>
{
    public Task<IReadOnlyList<WatchListDto>> Handle(GetWatchlistsQuery request, CancellationToken cancellationToken) =>
        repository.FetchWatchlists(request.UserId, cancellationToken);
}

public class GetWatchlistHandler(IWatchlistRepository repository) : IRequestHandler<GetWatchlistQuery, WatchListDto?>
{
    public Task<WatchListDto?> Handle(GetWatchlistQuery request, CancellationToken cancellationToken) =>
        repository.FetchWatchlist(request.UserId, request.Id, cancellationToken);
}