using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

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

public class GetLazyPortfoliosHandler(MarketWizardContext db) : IRequestHandler<GetLazyPortfoliosQuery, LazyPortfolioDtoItems>
{
    public async Task<LazyPortfolioDtoItems> Handle(GetLazyPortfoliosQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Max(1, request.PageSize);
        var offset = (int)Math.Min(((long)pageNumber - 1) * pageSize, int.MaxValue);
        var count = await db.LazyPortfolios.CountAsync(cancellationToken);
        var portfolios = await db.LazyPortfolios.AsNoTracking().Include(x => x.Items)
            .OrderBy(x => x.Id).Skip(offset).Take(pageSize).ToArrayAsync(cancellationToken);
        return new LazyPortfolioDtoItems(count, portfolios.Select(CatalogMappings.ToLazyPortfolio).ToArray());
    }
}

public class GetLazyPortfolioByIdHandler(MarketWizardContext db) : IRequestHandler<GetLazyPortfolioByIdQuery, LazyPortfolioDto?>
{
    public async Task<LazyPortfolioDto?> Handle(GetLazyPortfolioByIdQuery request, CancellationToken cancellationToken)
    {
        var portfolio = await db.LazyPortfolios.AsNoTracking().Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        return portfolio is null ? null : CatalogMappings.ToLazyPortfolio(portfolio);
    }
}

public class GetEtfsHandler(MarketWizardContext db) : IRequestHandler<GetEtfsQuery, IReadOnlyList<EtfThemeDto>>
{
    public async Task<IReadOnlyList<EtfThemeDto>> Handle(GetEtfsQuery request, CancellationToken cancellationToken) =>
        await db.EtfThemes.AsNoTracking().OrderBy(x => x.Id).Select(x =>
            new EtfThemeDto(x.Id, x.Name, x.Theme, x.Description, x.ImageUrl)).ToArrayAsync(cancellationToken);
}

public class GetEtfPageHandler(MarketWizardContext db) : IRequestHandler<GetEtfPageQuery, EtfThemeDtoItems>
{
    public async Task<EtfThemeDtoItems> Handle(GetEtfPageQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Max(1, request.PageSize);
        var offset = (int)Math.Min(((long)pageNumber - 1) * pageSize, int.MaxValue);
        var count = await db.EtfThemes.CountAsync(cancellationToken);
        var themes = await db.EtfThemes.AsNoTracking().OrderBy(x => x.Id).Skip(offset).Take(pageSize)
            .Select(x => new EtfThemeDto(x.Id, x.Name, x.Theme, x.Description, x.ImageUrl))
            .ToArrayAsync(cancellationToken);
        return new EtfThemeDtoItems(count, themes);
    }
}

public class GetEtfByIdHandler(MarketWizardContext db) : IRequestHandler<GetEtfByIdQuery, EtfThemeByIdDto?>
{
    public async Task<EtfThemeByIdDto?> Handle(GetEtfByIdQuery request, CancellationToken cancellationToken)
    {
        var theme = await db.EtfThemes.AsNoTracking().Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Theme == request.Id, cancellationToken);
        return theme is null ? null : new EtfThemeByIdDto(
            theme.Items.OrderBy(x => x.Isin).Select(x => new EtfByIdItemDto(x.Isin, x.Name, x.FundSize, x.Ter, x.UseOfProfits, x.FundDomicile, x.ReplicationMethod)).ToList(),
            theme.Name, theme.ImageUrl, theme.Description);
    }
}

public class GetEtfThemeDetailHandler(MarketWizardContext db) : IRequestHandler<GetEtfThemeDetailQuery, EtfThemeDetailDto?>
{
    public Task<EtfThemeDetailDto?> Handle(GetEtfThemeDetailQuery request, CancellationToken cancellationToken) =>
        db.EtfThemes.AsNoTracking().Where(x => x.Theme == request.Id)
            .Select(x => new EtfThemeDetailDto(x.Name, x.ImageUrl, x.Description))
            .SingleOrDefaultAsync(cancellationToken);
}

public class GetEtfFundHandler(MarketWizardContext db) : IRequestHandler<GetEtfFundQuery, EtfByIdItemDto?>
{
    public Task<EtfByIdItemDto?> Handle(GetEtfFundQuery request, CancellationToken cancellationToken) =>
        db.EtfFunds.AsNoTracking().Where(x => x.Isin == request.Isin && x.EtfTheme.Theme == request.Theme)
            .Select(x => new EtfByIdItemDto(x.Isin, x.Name, x.FundSize, x.Ter, x.UseOfProfits, x.FundDomicile, x.ReplicationMethod))
            .SingleOrDefaultAsync(cancellationToken);
}

public class GetStocksHandler(MarketWizardContext db) : IRequestHandler<GetStocksQuery, StockDtoItems>
{
    public async Task<StockDtoItems> Handle(GetStocksQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Max(1, request.PageSize);
        var offset = (int)Math.Min(((long)pageNumber - 1) * pageSize, int.MaxValue);
        var term = request.Search?.Trim();
        var query = db.Stocks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
            query = query.Where(x => x.Symbol.Contains(term) || x.Name.Contains(term) || x.Sector.Contains(term));
        var count = await query.CountAsync(cancellationToken);
        var stocks = await query.OrderBy(x => x.Symbol).Skip(offset).Take(pageSize)
            .Select(x => new StockDto(x.Symbol, x.Name, x.Exchange, x.Sector, x.Industry, x.Currency, x.Description, x.ImageUrl))
            .ToArrayAsync(cancellationToken);
        return new StockDtoItems(count, stocks);
    }
}

public class GetStockHandler(MarketWizardContext db) : IRequestHandler<GetStockQuery, StockDetailDto?>
{
    public async Task<StockDetailDto?> Handle(GetStockQuery request, CancellationToken cancellationToken)
    {
        var symbol = request.Symbol.Trim().ToUpperInvariant();
        var stock = await db.Stocks.AsNoTracking().Where(x => x.Symbol == symbol)
            .Select(x => new StockDto(x.Symbol, x.Name, x.Exchange, x.Sector, x.Industry, x.Currency, x.Description, x.ImageUrl))
            .SingleOrDefaultAsync(cancellationToken);
        if (stock is null) return null;
        var snapshot = await db.StockOverviewSnapshots.AsNoTracking().Where(x => x.StockSymbol == symbol)
            .OrderByDescending(x => x.AsOf).ThenByDescending(x => x.UpdatedAt).FirstOrDefaultAsync(cancellationToken);
        var overview = snapshot is null ? null : CatalogMappings.ToStockOverview(snapshot);
        return new StockDetailDto(stock.Symbol, stock.Name, stock.Exchange, stock.Sector, stock.Industry, stock.Currency, stock.Description, stock.ImageUrl, overview);
    }
}

public class SearchCatalogHandler(
    MarketWizardContext db)
    : IRequestHandler<SearchCatalogQuery, GlobalSearchDto>
{
    public async Task<GlobalSearchDto> Handle(SearchCatalogQuery request, CancellationToken cancellationToken)
    {
        var term = request.Search.Trim();
        var limit = Math.Clamp(request.Limit, 1, 20);
        if (term.Length == 0)
            return new GlobalSearchDto(term, []);

        var stockPage = await db.Stocks.AsNoTracking()
            .Where(x => x.Symbol.Contains(term) || x.Name.Contains(term) || x.Sector.Contains(term))
            .OrderBy(x => x.Symbol).Take(50)
            .Select(x => new StockDto(x.Symbol, x.Name, x.Exchange, x.Sector, x.Industry, x.Currency, x.Description, x.ImageUrl))
            .ToArrayAsync(cancellationToken);
        var stocks = stockPage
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

        var themes = await db.EtfThemes.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new EtfThemeDto(x.Id, x.Name, x.Theme, x.Description, x.ImageUrl))
            .ToArrayAsync(cancellationToken);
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

            var funds = await db.EtfFunds.AsNoTracking()
                .Where(x => x.EtfTheme.Theme == theme.Theme)
                .OrderBy(x => x.Isin)
                .Select(x => new EtfByIdItemDto(x.Isin, x.Name, x.FundSize, x.Ter, x.UseOfProfits, x.FundDomicile, x.ReplicationMethod))
                .ToArrayAsync(cancellationToken);

            foreach (var fund in funds)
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

        var portfolioEntities = await db.LazyPortfolios.AsNoTracking().Include(x => x.Items)
            .OrderBy(x => x.Id).ToArrayAsync(cancellationToken);
        var portfolios = portfolioEntities.Select(CatalogMappings.ToLazyPortfolio).ToArray();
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

internal static class CatalogMappings
{
    public static LazyPortfolioDto ToLazyPortfolio(LazyPortfolio portfolio) => new(
        portfolio.Id,
        portfolio.Name,
        portfolio.OneDay,
        portfolio.Ytd,
        portfolio.DividendYield,
        portfolio.PerformanceRank,
        portfolio.MaxDrawdown,
        portfolio.ExpenseRatio,
        portfolio.SharpeRatio,
        portfolio.Items.OrderBy(x => x.Id).Select(x =>
            new LazyPortfolioItemDto(x.Id, x.Weight, x.Ticker, x.Name, x.Themes, x.Type)).ToList(),
        portfolio.Description);

    public static StockOverviewDto ToStockOverview(StockOverviewSnapshot snapshot) => new(
        snapshot.MarketCapitalization,
        snapshot.DividendYield,
        snapshot.PriceToEarningsTtm,
        snapshot.BasicEpsTtm,
        snapshot.NetIncome,
        snapshot.Revenue,
        snapshot.SharesFloat,
        snapshot.Beta1y,
        snapshot.NextReportDate,
        snapshot.ReportPeriod,
        snapshot.EpsEstimate,
        snapshot.RevenueEstimate,
        snapshot.EmployeeCount,
        snapshot.EmployeeChange,
        snapshot.RevenuePerEmployee,
        snapshot.NetIncomePerEmployee,
        snapshot.Ceo,
        snapshot.Headquarters,
        snapshot.FoundedYear,
        snapshot.IpoDate,
        snapshot.Website,
        snapshot.CfiCode,
        snapshot.Isin,
        snapshot.DataSource,
        snapshot.AsOf);
}