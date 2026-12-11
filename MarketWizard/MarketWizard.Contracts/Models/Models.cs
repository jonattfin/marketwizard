using System.Text.Json.Serialization;

namespace MarketWizard.Contracts.Models;

public record PortfolioAssetDto(
    string Symbol,
    double NumberOfShares,
    double PricePerShare
);

public record PortfolioDto(
    string Id,
    string? Name = null,
    string? Description = null,
    string? ImageUrl = null,
    double? TotalValue = null,
    double? UnrealizedGain = null,
    DateTime? CreatedAt = null,
    int? Holdings = null,
    List<PortfolioAssetDto>? Assets = null
);

public record EtfThemeDto(
    int Id,
    string Name,
    string Theme,
    string? Description = null,
    string? ImageUrl = null
);

public record EtfThemeDtoItems(
    int NumberOfEtfThemes,
    EtfThemeDto[] Items);

public record EtfByIdItemDto(
    long Isin,
    string Name,
    double FundSize,
    double Ter,
    string UseOfProfits,
    string FundDomicile,
    string ReplicationMethod
);

public record EtfThemeByIdDto(
    List<EtfByIdItemDto> Items,
    string? Name = null,
    string? ImageUrl = null,
    string? Description = null
);

public record EtfThemeDetailDto(
    string? Name,
    string? ImageUrl,
    string? Description
);

public record StockDto(
    string Symbol,
    string Name,
    string Exchange,
    string Sector,
    string Industry,
    string Currency,
    string? Description = null,
    string? ImageUrl = null);

public record StockOverviewDto(
    double? MarketCapitalization,
    double? DividendYield,
    double? PriceToEarningsTtm,
    double? BasicEpsTtm,
    double? NetIncome,
    double? Revenue,
    double? SharesFloat,
    double? Beta1y,
    DateTime? NextReportDate,
    string? ReportPeriod,
    double? EpsEstimate,
    double? RevenueEstimate,
    int? EmployeeCount,
    double? EmployeeChange,
    double? RevenuePerEmployee,
    double? NetIncomePerEmployee,
    string? Ceo,
    string? Headquarters,
    int? FoundedYear,
    DateTime? IpoDate,
    string? Website,
    string? CfiCode,
    string? Isin,
    string? DataSource,
    DateTime? AsOf);

public record StockDetailDto(
    string Symbol,
    string Name,
    string Exchange,
    string Sector,
    string Industry,
    string Currency,
    string? Description,
    string? ImageUrl,
    StockOverviewDto? Overview);

public record StockDtoItems(int NumberOfStocks, StockDto[] Items);

public record IndiceSummaryDto(
    string Id,
    string? Name = null,
    string? Description = null,
    string? ImageUrl = null,
    double? TotalValue = null,
    double? UnrealizedGain = null,
    DateTime? CreatedAt = null,
    int? Holdings = null,
    List<PortfolioAssetDto>? Assets = null
);

public record IndicePerformancePointDto(
    string Name,
    double Performance
);

public record IndiceAreaDto(
    string Month,
    List<IndicePerformancePointDto> Indices
);

public record PortfolioPerformancePointDto(
    string Name,
    string Performance
);

public record PortfolioAreaDto(
    string Month,
    List<PortfolioPerformancePointDto> Portfolios
);

public record PortfoliosAreaDto(
    List<string> Portfolios,
    List<PortfolioAreaDto> Performance
);

public record IndicesAreaDto(
    List<string> Indices,
    List<IndiceAreaDto> Performance
);

// Watchlists

public enum WatchlistAssetType
{
    Etf,
    Stock,
    LazyPortfolio
}

public record AccountCredentialsDto(Guid Id, string Email, string PasswordHash);
public record AccountDto(Guid Id, string Email);

public record WatchlistItemDto(
    Guid Id,
    long Isin,
    string Name,
    int ThemeId,
    WatchlistAssetType AssetType = WatchlistAssetType.Etf,
    string? StockSymbol = null,
    int? LazyPortfolioId = null
)
{
    public string Ticker => Isin.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

public record WatchListDto(
    Guid Id,
    string Name,
    IReadOnlyList<WatchlistItemDto> Items
);

public record WatchlistSummaryDto(
    Guid Id,
    string Name,
    int ItemCount
);

public record WatchlistCountsDto(int WatchlistCount, int ItemCount);

public record WatchListPageDto(
    List<WatchListDto> Items,
    string? NextCursor = null
);

public enum AddWatchlistItemStatus
{
    Added,
    WatchlistNotFound,
    EtfNotFound,
    StockNotFound,
    LazyPortfolioNotFound,
    AlreadyExists
}

public record AddWatchlistItemResult(AddWatchlistItemStatus Status, WatchlistItemDto? Item = null);

public record PersonalPortfolioDto(
    Guid Id,
    string Name,
    IReadOnlyList<PortfolioEtfPurchaseDto> Purchases,
    IReadOnlyList<PortfolioStockPurchaseDto> StockPurchases
);

public record PersonalPortfolioSummaryDto(Guid Id, string Name);

public record PersonalPortfolioCountsDto(int PortfolioCount, int PurchaseCount);

public record PersonalOverviewSummaryDto(
    int WatchlistCount,
    int WatchlistItemCount,
    int PortfolioCount,
    int PortfolioPurchaseCount
);

public record PortfolioEtfPurchaseDto(
    Guid Id,
    long Isin,
    string Name,
    int ThemeId,
    decimal PricePerShare,
    decimal Shares
);

public record PortfolioStockPurchaseDto(
    Guid Id,
    string Symbol,
    string Name,
    decimal PricePerShare,
    decimal Shares
);

public enum AddPortfolioPurchaseStatus
{
    Added,
    PortfolioNotFound,
    EtfNotFound,
    AlreadyExists
}

public record AddPortfolioPurchaseResult(AddPortfolioPurchaseStatus Status, PortfolioEtfPurchaseDto? Purchase = null);

// Others

public record TopNewsDto(
    int Id,
    string Text,
    long? Date = null,
    double? Sentiment = null,
    string? Country = null,
    string? Source = null,
    string? Description = null,
    string? Url = null
);

public record TopNewsDataDto(
    List<TopNewsDto> Items,
    DateTime? Date = null,
    PaginationMetadata? Pagination = null
);

public record PortfolioPerformanceDto(
    string Id,
    string PortfolioName,
    [property: JsonPropertyName("7d")] double SevenDay,
    [property: JsonPropertyName("1y")] double OneYear
);

public record IndicePerformanceDto(
    int Id,
    string Name,
    string CountryCode,
    double RegularMarketChangePercent,
    double RegularMarketPrice
);

public record IndicePerformanceDataDto(
    List<IndicePerformanceDto> Items,
    DateTime? Date = null,
    PaginationMetadata? Pagination = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SectorType
{
    [JsonStringEnumMemberName("Basic Materials")]
    BasicMaterials,

    [JsonStringEnumMemberName("Telecom")]
    Telecom,

    [JsonStringEnumMemberName("Consumer Goods")]
    ConsumerGoods,

    [JsonStringEnumMemberName("Customer Staples")]
    CustomerStaples,

    [JsonStringEnumMemberName("Consumer Services")]
    ConsumerServices,

    [JsonStringEnumMemberName("Energy")]
    Energy,

    [JsonStringEnumMemberName("Financials")]
    Financials,

    [JsonStringEnumMemberName("Health Care")]
    HealthCare,

    [JsonStringEnumMemberName("Industrials")]
    Industrials,

    [JsonStringEnumMemberName("Materials")]
    Materials,

    [JsonStringEnumMemberName("Utilities")]
    Utilities,

    [JsonStringEnumMemberName("Technology")]
    Technology
}

public record SectorPerformanceDto(
    SectorType Type,
    double Change,
    string Country
);

public record SectorPerformanceDataDto(
    List<SectorPerformanceDto> Items,
    DateTime? Date = null,
    PaginationMetadata? Pagination = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CountryType
{
    [JsonStringEnumMemberName("United States")]
    Us,

    [JsonStringEnumMemberName("Canada")]
    Ca,

    [JsonStringEnumMemberName("United Kingdom")]
    Gb,

    [JsonStringEnumMemberName("Germany")]
    De,

    [JsonStringEnumMemberName("France")]
    Fr,

    [JsonStringEnumMemberName("Australia")]
    Au
}

public record EquityDto(
    CountryType Country,
    double Change,
    double LastPrice,
    long Volume
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LazyItemType
{
    [JsonStringEnumMemberName("s")]
    S,

    [JsonStringEnumMemberName("c")]
    C,

    [JsonStringEnumMemberName("f")]
    F
}

public record LazyPortfolioItemDto(
    int Id,
    double Weight,
    string Ticker,
    string Name,
    string Themes,
    LazyItemType Type
);

public record LazyPortfolioDtoItems(
    int NumberOfLazyPortfolios,
    LazyPortfolioDto[] Items);

public record LazyPortfolioDto(
    int Id,
    string Name,
    [property: JsonPropertyName("1d")] double OneDay,
    [property: JsonPropertyName("ytd")] double Ytd,
    double DividendYield,
    int PerformanceRank,
    double MaxDrawdown,
    double ExpenseRatio,
    double SharpeRatio,
    List<LazyPortfolioItemDto> Items,
    string? Description = null
);

public enum SearchResultType
{
    Stock,
    EtfTheme,
    Etf,
    LazyPortfolio,
    Page
}

public record SearchResultDto(
    SearchResultType Type,
    string Id,
    string Title,
    string? Subtitle,
    string? Symbol,
    string Href,
    string? ImageUrl = null);

public record SearchGroupDto(
    SearchResultType Type,
    string Label,
    IReadOnlyList<SearchResultDto> Items);

public record GlobalSearchDto(
    string Query,
    IReadOnlyList<SearchGroupDto> Groups);

public record TreeMapCompanyDto(
    string Company,
    double Change
);

public record TreeMapDto(
    SectorType Sector,
    List<TreeMapCompanyDto> Companies
);

public record GainersDto(
    SectorType Type,
    double Change,
    string Country
);

public record GainersDataDto(
    List<GainersDto> Items,
    DateTime? Date = null,
    PaginationMetadata? Pagination = null
);

public record LosersDto(
    SectorType Type,
    double Change,
    string Country
);

public record LosersDataDto(
    List<LosersDto> Items,
    DateTime? Date = null,
    PaginationMetadata? Pagination = null
);

public record TopIndustriesDto(
    SectorType Type,
    double Change,
    string Country
);

public record TopIndustriesDataDto(
    List<TopIndustriesDto> Items,
    DateTime? Date = null,
    PaginationMetadata? Pagination = null
);

public record WorstIndustriesDto(
    SectorType Type,
    double Change,
    string Country
);

public record WorstIndustriesDataDto(
    List<WorstIndustriesDto> Items,
    DateTime? Date = null,
    PaginationMetadata? Pagination = null
);

public record PaginationMetadata(
    int Offset,
    int First,
    int TotalCount,
    bool HasNextPage,
    string? EndCursor
);