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
public record GetStockQuery(string Symbol) : IRequest<StockDetailDto?>;
public record SearchCatalogQuery(string Search, int Limit = 12) : IRequest<GlobalSearchDto>;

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

public class GetStockHandler(IStockRepository repository) : IRequestHandler<GetStockQuery, StockDetailDto?>
{
    public Task<StockDetailDto?> Handle(GetStockQuery request, CancellationToken cancellationToken) =>
        repository.FetchStock(request.Symbol, cancellationToken);
}

public class SearchCatalogHandler(
    IStockRepository stockRepository,
    IEtfRepository etfRepository,
    IPortfolioRepository portfolioRepository)
    : IRequestHandler<SearchCatalogQuery, GlobalSearchDto>
{
    public async Task<GlobalSearchDto> Handle(SearchCatalogQuery request, CancellationToken cancellationToken)
    {
        var term = request.Search.Trim();
        var limit = Math.Clamp(request.Limit, 1, 20);
        if (term.Length == 0)
            return new GlobalSearchDto(term, []);

        var stockPage = await stockRepository.FetchStocks(1, 50, term, cancellationToken);
        var stocks = stockPage.Items
            .Select(stock => new SearchCandidate(
                new SearchResultDto(
                    SearchResultType.Stock,
                    stock.Symbol,
                    stock.Name,
                    string.Join(" | ", stock.Exchange, stock.Sector).Trim(),
                    stock.Symbol,
                    $"/stocks/{Uri.EscapeDataString(stock.Symbol)}",
                    stock.ImageUrl),
                MatchRank(term, stock.Symbol, stock.Name)))
            .Where(candidate => candidate.Rank >= 0)
            .OrderBy(candidate => candidate.Rank)
            .ThenBy(candidate => candidate.Result.Title, StringComparer.OrdinalIgnoreCase)
            .Select(candidate => candidate.Result)
            .Take(limit)
            .ToArray();

        var themes = await etfRepository.FetchEtfs(cancellationToken);
        var themeResults = new List<SearchCandidate>();
        var etfResults = new List<SearchCandidate>();

        foreach (var theme in themes)
        {
            var themeRank = MatchRank(term, theme.Name, theme.Theme, theme.Description);
            if (themeRank >= 0)
            {
                themeResults.Add(new SearchCandidate(
                    new SearchResultDto(
                        SearchResultType.EtfTheme,
                        theme.Id.ToString(),
                        theme.Name,
                        "ETF theme",
                        theme.Theme,
                        $"/etfs/theme/{Uri.EscapeDataString(theme.Theme)}",
                        theme.ImageUrl),
                    themeRank));
            }

            var detail = await etfRepository.FetchEtfById(theme.Theme, cancellationToken);
            if (detail is null)
                continue;

            foreach (var fund in detail.Items)
            {
                var fundRank = MatchRank(term, fund.Name, fund.Isin.ToString());
                if (fundRank < 0)
                    continue;

                etfResults.Add(new SearchCandidate(
                    new SearchResultDto(
                        SearchResultType.Etf,
                        fund.Isin.ToString(),
                        fund.Name,
                        $"{theme.Name} | ISIN {fund.Isin}",
                        fund.Isin.ToString(),
                        $"/etfs/isin/{Uri.EscapeDataString(fund.Isin.ToString())}?theme={Uri.EscapeDataString(theme.Theme)}",
                        theme.ImageUrl),
                    fundRank));
            }
        }

        var orderedThemeResults = themeResults
            .OrderBy(candidate => candidate.Rank)
            .ThenBy(candidate => candidate.Result.Title, StringComparer.OrdinalIgnoreCase)
            .Select(candidate => candidate.Result)
            .Take(limit)
            .ToArray();
        var orderedEtfResults = etfResults
            .OrderBy(candidate => candidate.Rank)
            .ThenBy(candidate => candidate.Result.Title, StringComparer.OrdinalIgnoreCase)
            .Select(candidate => candidate.Result)
            .Take(limit)
            .ToArray();

        var portfolios = await portfolioRepository.FetchAllLazyPortfolios(cancellationToken);
        var portfolioResults = portfolios
            .Select(portfolio =>
            {
                var fields = new[] { portfolio.Name, portfolio.Description }
                    .Concat(portfolio.Items.SelectMany(item => new[] { item.Ticker, item.Name }))
                    .Where(value => value is not null)
                    .Cast<string>()
                    .ToArray();
                return new SearchCandidate(
                    new SearchResultDto(
                        SearchResultType.LazyPortfolio,
                        portfolio.Id.ToString(),
                        portfolio.Name,
                        portfolio.Description is { Length: > 0 } ? Truncate(portfolio.Description, 90) : "Lazy portfolio",
                        null,
                        $"/lazy-portfolios/{portfolio.Id}",
                        null),
                    MatchRank(term, fields));
            })
            .Where(candidate => candidate.Rank >= 0)
            .OrderBy(candidate => candidate.Rank)
            .ThenBy(candidate => candidate.Result.Title, StringComparer.OrdinalIgnoreCase)
            .Select(candidate => candidate.Result)
            .Take(limit)
            .ToArray();

        var pageResults = StaticPages
            .Select(page => new SearchCandidate(page, MatchRank(term, page.Title, page.Subtitle)))
            .Where(candidate => candidate.Rank >= 0)
            .OrderBy(candidate => candidate.Rank)
            .ThenBy(candidate => candidate.Result.Title, StringComparer.OrdinalIgnoreCase)
            .Select(candidate => candidate.Result)
            .Take(limit)
            .ToArray();

        var groups = new List<SearchGroupDto>();
        if (stocks.Length > 0)
            groups.Add(new SearchGroupDto(SearchResultType.Stock, "Stocks", stocks));
        if (orderedEtfResults.Length > 0)
            groups.Add(new SearchGroupDto(SearchResultType.Etf, "ETFs", orderedEtfResults));
        if (orderedThemeResults.Length > 0)
            groups.Add(new SearchGroupDto(SearchResultType.EtfTheme, "ETF themes", orderedThemeResults));
        if (portfolioResults.Length > 0)
            groups.Add(new SearchGroupDto(SearchResultType.LazyPortfolio, "Lazy portfolios", portfolioResults));
        if (pageResults.Length > 0)
            groups.Add(new SearchGroupDto(SearchResultType.Page, "Pages", pageResults));

        var remaining = limit;
        var boundedGroups = groups
            .Select(group =>
            {
                var take = Math.Min(group.Items.Count, remaining);
                remaining -= take;
                return group with { Items = group.Items.Take(take).ToArray() };
            })
            .Where(group => group.Items.Count > 0)
            .ToArray();

        return new GlobalSearchDto(term, boundedGroups);
    }

    private sealed record SearchCandidate(SearchResultDto Result, int Rank);

    private static readonly SearchResultDto[] StaticPages =
    [
        new(SearchResultType.Page, "dashboard", "Dashboard", "Explore markets", null, "/"),
        new(SearchResultType.Page, "sentiment", "Investor sentiment", "Fear and greed", null, "/sentiment"),
        new(SearchResultType.Page, "maps", "Maps", "Market performance map", null, "/maps"),
        new(SearchResultType.Page, "lazy-portfolios", "Lazy portfolios", "Curated portfolio strategies", null, "/lazy-portfolios"),
        new(SearchResultType.Page, "etfs", "ETFs", "Discover ETFs", null, "/etfs"),
        new(SearchResultType.Page, "stocks", "Stocks", "Discover stocks", null, "/stocks"),
    ];

    private static int MatchRank(string term, params string?[] fields)
    {
        var normalizedTerm = term.Trim();
        if (normalizedTerm.Length == 0)
            return -1;

        var best = -1;
        foreach (var field in fields.Where(field => !string.IsNullOrWhiteSpace(field)))
        {
            var value = field!.Trim();
            var rank = value.Equals(normalizedTerm, StringComparison.OrdinalIgnoreCase)
                ? 0
                : value.StartsWith(normalizedTerm, StringComparison.OrdinalIgnoreCase)
                    ? 1
                    : value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        .Any(word => word.Equals(normalizedTerm, StringComparison.OrdinalIgnoreCase))
                        ? 2
                        : value.Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase)
                            ? 3
                            : -1;
            if (rank >= 0 && (best < 0 || rank < best))
                best = rank;
        }
        return best;
    }

    private static string Truncate(string value, int length)
    {
        var normalized = value.ReplaceLineEndings(" ").Trim();
        return normalized.Length <= length ? normalized : normalized[..length].TrimEnd() + "...";
    }
}