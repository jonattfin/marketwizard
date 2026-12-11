using System.Text.Json;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.MarketData.Infrastructure.Repositories;

public class CronJobRepository(MarketWizardContext context) : ICronJobRepository
{
    public async Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var date = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);
        var nextDate = date.AddDays(1);
        var rows = await context.CronJobs
            .Where(item => item.Date >= date && item.Date < nextDate)
            .ToListAsync(cancellationToken);
        var saved = rows.OrderBy(item => item.Date).FirstOrDefault();
        if (saved is null)
        {
            saved = new CronJob { Id = Guid.NewGuid(), Date = date };
            await context.CronJobs.AddAsync(saved, cancellationToken);
        }
        else
        {
            context.CronJobs.RemoveRange(rows.Where(item => item.Id != saved.Id));
            saved.Date = date;
        }

        saved.TopNews = JsonSerializer.Serialize(snapshot.TopNews);
        saved.IndexPerformance = JsonSerializer.Serialize(snapshot.IndicesPerformance);
        saved.SectorPerformance = JsonSerializer.Serialize(snapshot.SectorPerformance);
        saved.MapPerformance = JsonSerializer.Serialize(snapshot.MapPerformance);
        saved.TopIndustries = JsonSerializer.Serialize(snapshot.TopIndustries);
        saved.WorstIndustries = JsonSerializer.Serialize(snapshot.WorstIndustries);
        saved.Gainers = JsonSerializer.Serialize(snapshot.Gainers);
        saved.Losers = JsonSerializer.Serialize(snapshot.Losers);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task CacheSnapshotAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Live snapshots are cached by CachedCronJobRepository.");

    public Task<MarketSnapshot?> GetCachedSnapshotAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Live snapshots are cached by CachedCronJobRepository.");
    
    public async Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = await Latest(cancellationToken);
        var data = Read<TopNewsDataDto>(snapshot?.TopNews) ?? new TopNewsDataDto([]);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            static item => item.Country);
    }

    public async Task<IndicePerformanceDataDto> FetchIndicesPerformance(
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = await Latest(cancellationToken);
        var data = Read<IndicePerformanceDataDto>(snapshot?.IndexPerformance) ?? new IndicePerformanceDataDto([]);
        return Page(data, data.Items, null, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            static _ => null);
    }

    public async Task<SectorPerformanceDataDto> FetchSectorPerformance(IReadOnlyList<string> countries,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = await Latest(cancellationToken);
        var data = Read<SectorPerformanceDataDto>(snapshot?.SectorPerformance) ?? new SectorPerformanceDataDto([]);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            static item => item.Country);
    }

    public async Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(CancellationToken cancellationToken = default) =>
        Read<List<TreeMapDto>>((await Latest(cancellationToken))?.MapPerformance) ?? [];

    public async Task<TopIndustriesDataDto> FetchTopIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = await Latest(cancellationToken);
        var data = ReadPeriod<TopIndustriesDataDto>(snapshot?.TopIndustries, period) ?? new TopIndustriesDataDto([]);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            static item => item.Country);
    }

    public async Task<WorstIndustriesDataDto> FetchWorstIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = await Latest(cancellationToken);
        var data = ReadPeriod<WorstIndustriesDataDto>(snapshot?.WorstIndustries, period) ?? new WorstIndustriesDataDto([]);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            static item => item.Country);
    }

    public async Task<GainersDataDto> FetchGainers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = await Latest(cancellationToken);
        var data = ReadPeriod<GainersDataDto>(snapshot?.Gainers, period) ?? new GainersDataDto([]);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            static item => item.Country);
    }

    public async Task<LosersDataDto> FetchLosers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = await Latest(cancellationToken);
        var data = ReadPeriod<LosersDataDto>(snapshot?.Losers, period) ?? new LosersDataDto([]);
        return Page(data, data.Items, countries, offset, first,
            (items, pagination) => data with { Items = items, Pagination = pagination },
            static item => item.Country);
    }

    private Task<CronJob?> Latest(CancellationToken cancellationToken) =>
        context.CronJobs.AsNoTracking().OrderByDescending(x => x.Date).FirstOrDefaultAsync(cancellationToken);

    private static T? Read<T>(string? json) => json is null ? default : JsonSerializer.Deserialize<T>(json);

    private static T? ReadPeriod<T>(string? json, string? period) where T : class
    {
        var values = Read<Dictionary<string, T>>(json);
        var key = string.IsNullOrWhiteSpace(period) ? "1" : period.Trim();
        return values is not null && values.TryGetValue(key, out var value) ? value : null;
    }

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