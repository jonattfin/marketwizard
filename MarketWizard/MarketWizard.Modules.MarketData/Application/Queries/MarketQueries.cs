using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.MarketData.Application.Queries;

public record GetIndicesQuery(int Offset = 0, int First = 10) : IRequest<IndicePerformanceDataDto>;
public record GetTopNewsQuery(string[] Countries, int Offset = 0, int First = 10) : IRequest<TopNewsDataDto>;
public record GetGainersQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<GainersDataDto>;
public record GetLosersQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<LosersDataDto>;
public record GetTopIndustriesQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<TopIndustriesDataDto>;
public record GetWorstIndustriesQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<WorstIndustriesDataDto>;
public record GetSectorPerformanceQuery(string[] Countries, int Offset = 0, int First = 10) : IRequest<SectorPerformanceDataDto>;
public record GetMapPerformanceQuery : IRequest<IReadOnlyList<TreeMapDto>>;

public class GetIndicesHandler(ICronJobRepository repository) : IRequestHandler<GetIndicesQuery, IndicePerformanceDataDto>
{
    public Task<IndicePerformanceDataDto> Handle(GetIndicesQuery request, CancellationToken cancellationToken) => repository.FetchIndicesPerformance(cancellationToken, request.Offset, request.First);
}

public class GetTopNewsHandler(ICronJobRepository repository) : IRequestHandler<GetTopNewsQuery, TopNewsDataDto>
{
    public Task<TopNewsDataDto> Handle(GetTopNewsQuery request, CancellationToken cancellationToken) => repository.FetchTopNews(request.Countries, cancellationToken, request.Offset, request.First);
}

public class GetGainersHandler(ICronJobRepository repository) : IRequestHandler<GetGainersQuery, GainersDataDto>
{
    public Task<GainersDataDto> Handle(GetGainersQuery request, CancellationToken cancellationToken) => repository.FetchGainers(request.Countries, request.Period, cancellationToken, request.Offset, request.First);
}

public class GetLosersHandler(ICronJobRepository repository) : IRequestHandler<GetLosersQuery, LosersDataDto>
{
    public Task<LosersDataDto> Handle(GetLosersQuery request, CancellationToken cancellationToken) => repository.FetchLosers(request.Countries, request.Period, cancellationToken, request.Offset, request.First);
}

public class GetTopIndustriesHandler(ICronJobRepository repository) : IRequestHandler<GetTopIndustriesQuery, TopIndustriesDataDto>
{
    public Task<TopIndustriesDataDto> Handle(GetTopIndustriesQuery request, CancellationToken cancellationToken) => repository.FetchTopIndustries(request.Countries, request.Period, cancellationToken, request.Offset, request.First);
}

public class GetWorstIndustriesHandler(ICronJobRepository repository) : IRequestHandler<GetWorstIndustriesQuery, WorstIndustriesDataDto>
{
    public Task<WorstIndustriesDataDto> Handle(GetWorstIndustriesQuery request, CancellationToken cancellationToken) => repository.FetchWorstIndustries(request.Countries, request.Period, cancellationToken, request.Offset, request.First);
}

public class GetSectorPerformanceHandler(ICronJobRepository repository) : IRequestHandler<GetSectorPerformanceQuery, SectorPerformanceDataDto>
{
    public Task<SectorPerformanceDataDto> Handle(GetSectorPerformanceQuery request, CancellationToken cancellationToken) => repository.FetchSectorPerformance(request.Countries, cancellationToken, request.Offset, request.First);
}

public class GetMapPerformanceHandler(ICronJobRepository repository) : IRequestHandler<GetMapPerformanceQuery, IReadOnlyList<TreeMapDto>>
{
    public Task<IReadOnlyList<TreeMapDto>> Handle(GetMapPerformanceQuery request, CancellationToken cancellationToken) => repository.FetchMapPerformance(cancellationToken);
}