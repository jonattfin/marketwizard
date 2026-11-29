using MarketWizard.Application.Queries;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using HotChocolate;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Server.Models;

public class Query
{
    public SessionResponse GetSession([Service] IHttpContextAccessor httpContextAccessor)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        var email = principal?.Identity?.IsAuthenticated == true ? principal.Identity.Name : null;
        return new SessionResponse(email is not null, email);
    }

    public async Task<IReadOnlyList<WatchlistResponse>> GetWatchlists(
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] MarketWizardContext db,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var lists = await db.Watchlists.AsNoTracking()
            .Where(list => list.UserId == userId)
            .Include(list => list.Items)
            .ThenInclude(item => item.EtfFund)
            .OrderBy(list => list.CreatedAt)
            .ToListAsync(cancellationToken);
        return lists.Select(WatchlistResponse.From).ToArray();
    }

    public async Task<WatchlistResponse?> GetWatchlist(
        Guid id,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] MarketWizardContext db,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var list = await db.Watchlists.AsNoTracking()
            .Where(item => item.Id == id && item.UserId == userId)
            .Include(item => item.Items)
            .ThenInclude(item => item.EtfFund)
            .SingleOrDefaultAsync(cancellationToken);
        return list is null ? null : WatchlistResponse.From(list);
    }
    public Task<IndicePerformanceDataDto> GetIndices(ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetIndicesQuery(), cancellationToken);

    public Task<TopNewsDataDto> GetTopNews(string[] countries, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetTopNewsQuery(countries), cancellationToken);

    public Task<GainersDataDto> GetTopGainers(string[] countries, string period, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetGainersQuery(countries, period), cancellationToken);

    public Task<LosersDataDto> GetTopLosers(string[] countries, string period, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetLosersQuery(countries, period), cancellationToken);

    public Task<TopIndustriesDataDto> GetTopIndustries(string[] countries, string period, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetTopIndustriesQuery(countries, period), cancellationToken);

    public Task<WorstIndustriesDataDto> GetWorstIndustries(string[] countries, string period, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetWorstIndustriesQuery(countries, period), cancellationToken);

    public Task<SectorPerformanceDataDto> GetSectorPerformance(string[] countries, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetSectorPerformanceQuery(countries), cancellationToken);

    public Task<IReadOnlyList<TreeMapDto>> GetMapPerformance(ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetMapPerformanceQuery(), cancellationToken);

    public Task<LazyPortfolioDtoItems> GetLazyPortfolios(ISender sender, CancellationToken cancellationToken, int pageNumber = 1, int pageSize = 5) =>
        sender.Send(new GetLazyPortfoliosQuery(pageNumber, pageSize), cancellationToken);

    public Task<LazyPortfolioDto?> GetLazyPortfolioById(int id, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetLazyPortfolioByIdQuery(id), cancellationToken);

    public Task<IReadOnlyList<EtfThemeDto>> GetEtfs(ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetEtfsQuery(), cancellationToken);

    public Task<EtfThemeDtoItems> GetEtfPage(ISender sender, CancellationToken cancellationToken, int pageNumber = 1, int pageSize = 10) =>
        sender.Send(new GetEtfPageQuery(pageNumber, pageSize), cancellationToken);

    public Task<EtfThemeByIdDto?> GetEtfById(string id, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetEtfByIdQuery(id), cancellationToken);
}