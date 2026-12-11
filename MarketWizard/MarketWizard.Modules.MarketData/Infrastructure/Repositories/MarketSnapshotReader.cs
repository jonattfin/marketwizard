using MarketWizard.Contracts.Models;

namespace MarketWizard.Modules.MarketData.Infrastructure.Repositories;

internal static class MarketSnapshotReader
{
    public static TopNewsDataDto TopNews(
        MarketSnapshot snapshot,
        IReadOnlyList<string>? countries,
        int offset,
        int first) =>
        Page(snapshot.TopNews, snapshot.TopNews.Items, countries, offset, first,
            (items, pagination) => snapshot.TopNews with { Items = items, Pagination = pagination },
            item => item.Country);

    public static IndicePerformanceDataDto Indices(
        MarketSnapshot snapshot,
        int offset,
        int first) =>
        Page(snapshot.IndicesPerformance, snapshot.IndicesPerformance.Items, null, offset, first,
            (items, pagination) => snapshot.IndicesPerformance with { Items = items, Pagination = pagination },
            _ => null);

    public static SectorPerformanceDataDto Sectors(
        MarketSnapshot snapshot,
        IReadOnlyList<string> countries,
        int offset,
        int first) =>
        Page(snapshot.SectorPerformance, snapshot.SectorPerformance.Items, countries, offset, first,
            (items, pagination) => snapshot.SectorPerformance with { Items = items, Pagination = pagination },
            item => item.Country);

    public static TopIndustriesDataDto TopIndustries(
        MarketSnapshot snapshot,
        IReadOnlyList<string> countries,
        string period,
        int offset,
        int first)
    {
        var data = GetPeriod(snapshot.TopIndustries, period);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            item => item.Country);
    }

    public static WorstIndustriesDataDto WorstIndustries(
        MarketSnapshot snapshot,
        IReadOnlyList<string> countries,
        string period,
        int offset,
        int first)
    {
        var data = GetPeriod(snapshot.WorstIndustries, period);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            item => item.Country);
    }

    public static GainersDataDto Gainers(
        MarketSnapshot snapshot,
        IReadOnlyList<string> countries,
        string? period,
        int offset,
        int first)
    {
        var data = GetPeriod(snapshot.Gainers, period);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            item => item.Country);
    }

    public static LosersDataDto Losers(
        MarketSnapshot snapshot,
        IReadOnlyList<string> countries,
        string? period,
        int offset,
        int first)
    {
        var data = GetPeriod(snapshot.Losers, period);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            item => item.Country);
    }

    private static T GetPeriod<T>(IReadOnlyDictionary<string, T> values, string? period)
        where T : class
    {
        var key = string.IsNullOrWhiteSpace(period) ? "1" : period.Trim();
        return values.TryGetValue(key, out var value)
            ? value
            : CreateEmpty<T>();
    }

    private static T CreateEmpty<T>() where T : class =>
        typeof(T) == typeof(TopIndustriesDataDto)
            ? (T)(object)new TopIndustriesDataDto([])
            : typeof(T) == typeof(WorstIndustriesDataDto)
                ? (T)(object)new WorstIndustriesDataDto([])
                : typeof(T) == typeof(GainersDataDto)
                    ? (T)(object)new GainersDataDto([])
                    : (T)(object)new LosersDataDto([]);

    private static T Page<T, TItem>(
        T data,
        IReadOnlyList<TItem> items,
        IReadOnlyList<string>? countries,
        int offset,
        int first,
        Func<List<TItem>, PaginationMetadata, T> withPage,
        Func<TItem, string?> country)
    {
        var selected = countries is { Count: > 0 }
            ? new HashSet<string>(countries.Select(CleanCountry), StringComparer.OrdinalIgnoreCase)
            : null;
        var filtered = selected is null
            ? items.ToList()
            : items.Where(item => country(item) is { } value && selected.Contains(CleanCountry(value))).ToList();

        var safeOffset = Math.Max(0, offset);
        var safeFirst = Math.Clamp(first, 1, 100);
        var page = filtered.Skip(safeOffset).Take(safeFirst).ToList();
        var nextOffset = safeOffset + safeFirst;
        var hasNextPage = nextOffset < filtered.Count;
        var endCursor = hasNextPage
            ? Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(nextOffset.ToString()))
            : null;
        var pagination = new PaginationMetadata(safeOffset, safeFirst, filtered.Count, hasNextPage, endCursor);
        return withPage(page, pagination);
    }

    private static string CleanCountry(string country) => country.Trim();
}
