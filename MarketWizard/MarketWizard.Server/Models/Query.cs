using MarketWizard.Contracts.Models;
using HotChocolate;
using MarketWizard.Modules.Catalog.Application.Queries;
using MarketWizard.Modules.MarketData.Application.Queries;
using MarketWizard.Modules.Sentiment.Application.Queries;
using MarketWizard.Modules.Workspace.Application.Queries;
using MediatR;

namespace MarketWizard.Server.Models;

public class Query
{
    private static int DecodeOffset(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
            return 0;
        try
        {
            var bytes = Convert.FromBase64String(cursor);
            var text = System.Text.Encoding.UTF8.GetString(bytes);
            return int.TryParse(text, out var offset) && offset >= 0 ? offset : 0;
        }
        catch (FormatException)
        {
            return 0;
        }
    }

    public SessionResponse GetSession([Service] IHttpContextAccessor httpContextAccessor)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        var email = principal?.Identity?.IsAuthenticated == true ? principal.Identity.Name : null;
        return new SessionResponse(email is not null, email);
    }

    [UsePaging]
    public async Task<IEnumerable<WatchlistSummaryResponse>> GetWatchlistConnection(
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var lists = await sender.Send(new GetWatchlistsQuery(userId), cancellationToken);
        return lists.Select(WatchlistSummaryResponse.From).ToArray();
    }

    public async Task<WatchlistResponse?> GetWatchlist(
        Guid id,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var list = await sender.Send(new GetWatchlistQuery(userId, id), cancellationToken);
        return list is null ? null : WatchlistResponse.From(list);
    }

    [UsePaging(IncludeTotalCount = true)]
    public async Task<IEnumerable<PersonalPortfolioSummaryResponse>> GetPortfolioConnection(
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var portfolios = await sender.Send(new GetPortfoliosQuery(userId), cancellationToken);
        return portfolios.Select(PersonalPortfolioSummaryResponse.From).ToArray();
    }

    public async Task<PersonalOverviewSummaryDto> GetPersonalOverviewSummary(
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        return await sender.Send(new GetPersonalOverviewSummaryQuery(userId), cancellationToken);
    }

    public async Task<PersonalPortfolioResponse?> GetPortfolio(
        Guid id,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = GraphQlIdentity.RequireUserId(httpContextAccessor.HttpContext);
        var portfolio = await sender.Send(new GetPortfolioQuery(userId, id), cancellationToken);
        return portfolio is null ? null : PersonalPortfolioResponse.From(portfolio);
    }

    public Task<IndicePerformanceDataDto> GetIndices(ISender sender, CancellationToken cancellationToken, int first = 10, string? after = null)
    {
        var offset = DecodeOffset(after);
        return sender.Send(new GetIndicesQuery(offset, first), cancellationToken);
    }

    public Task<SentimentSnapshotDto?> GetSentiment(ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetSentimentQuery(), cancellationToken);

    public Task<TopNewsDataDto> GetTopNews(string[] countries, ISender sender, CancellationToken cancellationToken, int first = 10, string? after = null)
    {
        var offset = DecodeOffset(after);
        return sender.Send(new GetTopNewsQuery(countries, offset, first), cancellationToken);
    }

    public Task<GainersDataDto> GetTopGainers(string[] countries, string period, ISender sender, CancellationToken cancellationToken, int first = 10, string? after = null)
    {
        var offset = DecodeOffset(after);
        return sender.Send(new GetGainersQuery(countries, period, offset, first), cancellationToken);
    }

    public Task<LosersDataDto> GetTopLosers(string[] countries, string period, ISender sender, CancellationToken cancellationToken, int first = 10, string? after = null)
    {
        var offset = DecodeOffset(after);
        return sender.Send(new GetLosersQuery(countries, period, offset, first), cancellationToken);
    }

    public Task<TopIndustriesDataDto> GetTopIndustries(string[] countries, string period, ISender sender, CancellationToken cancellationToken, int first = 10, string? after = null)
    {
        var offset = DecodeOffset(after);
        return sender.Send(new GetTopIndustriesQuery(countries, period, offset, first), cancellationToken);
    }

    public Task<WorstIndustriesDataDto> GetWorstIndustries(string[] countries, string period, ISender sender, CancellationToken cancellationToken, int first = 10, string? after = null)
    {
        var offset = DecodeOffset(after);
        return sender.Send(new GetWorstIndustriesQuery(countries, period, offset, first), cancellationToken);
    }

    public Task<SectorPerformanceDataDto> GetSectorPerformance(string[] countries, ISender sender, CancellationToken cancellationToken, int first = 10, string? after = null)
    {
        var offset = DecodeOffset(after);
        return sender.Send(new GetSectorPerformanceQuery(countries, offset, first), cancellationToken);
    }

    public Task<IReadOnlyList<TreeMapDto>> GetMapPerformance(ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetMapPerformanceQuery(), cancellationToken);

    public Task<LazyPortfolioDtoItems> GetLazyPortfolios(ISender sender, CancellationToken cancellationToken, int pageNumber = 1, int pageSize = 5) =>
        sender.Send(new GetLazyPortfoliosQuery(pageNumber, pageSize), cancellationToken);

    [UsePaging(IncludeTotalCount = true)]
    public async Task<IEnumerable<LazyPortfolioDto>> GetLazyPortfolioConnection(ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new GetAllLazyPortfoliosQuery(), cancellationToken);

    public Task<LazyPortfolioDto?> GetLazyPortfolioById(int id, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetLazyPortfolioByIdQuery(id), cancellationToken);

    [UsePaging(IncludeTotalCount = true)]
    public async Task<IEnumerable<EtfThemeDto>> GetEtfThemes(string? search, ISender sender, CancellationToken cancellationToken)
    {
        var themes = await sender.Send(new GetEtfsQuery(), cancellationToken);
        var term = search?.Trim();
        return string.IsNullOrEmpty(term) ? themes : themes.Where(theme =>
            theme.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            theme.Theme.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    public Task<EtfThemeDtoItems> GetEtfPage(ISender sender, CancellationToken cancellationToken, int pageNumber = 1, int pageSize = 10) =>
        sender.Send(new GetEtfPageQuery(pageNumber, pageSize), cancellationToken);

    public async Task<EtfThemeDetailResponse?> GetEtfById(
        string id, ISender sender, CancellationToken cancellationToken)
    {
        var theme = await sender.Send(new GetEtfThemeDetailQuery(id), cancellationToken);
        return theme is null ? null : EtfThemeDetailResponse.From(theme);
    }

    public Task<EtfByIdItemDto?> GetEtfFund(
        string theme, long isin, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetEtfFundQuery(theme, isin), cancellationToken);

    [UsePaging(IncludeTotalCount = true)]
    public async Task<IEnumerable<StockDto>> GetStockConnection(
        string? search,
        ISender sender,
        CancellationToken cancellationToken,
        int first = 10,
        string? after = null)
    {
        var offset = DecodeOffset(after);
        var page = await sender.Send(new GetStocksQuery(offset / Math.Max(first, 1) + 1, first, search), cancellationToken);
        return page.Items;
    }

    public Task<StockDtoItems> GetStockPage(
        ISender sender,
        CancellationToken cancellationToken,
        int pageNumber = 1,
        int pageSize = 10,
        string? search = null) =>
        sender.Send(new GetStocksQuery(pageNumber, pageSize, search), cancellationToken);

    public Task<StockDetailDto?> GetStock(string symbol, ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetStockQuery(symbol), cancellationToken);

    public Task<GlobalSearchDto> GetGlobalSearch(
        string search,
        ISender sender,
        CancellationToken cancellationToken,
        int limit = 12) =>
        sender.Send(new SearchCatalogQuery(search, limit), cancellationToken);
}