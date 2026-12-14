using MarketWizard.Contracts.Models;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MarketWizard.Modules.MarketData.Application.Queries;

public record GetIndicesQuery(int Offset = 0, int First = 10) : IRequest<IndicePerformanceDataDto>;
public record GetTopNewsQuery(string[] Countries, int Offset = 0, int First = 10) : IRequest<TopNewsDataDto>;
public record GetGainersQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<GainersDataDto>;
public record GetLosersQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<LosersDataDto>;
public record GetTopIndustriesQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<TopIndustriesDataDto>;
public record GetWorstIndustriesQuery(string[] Countries, string Period, int Offset = 0, int First = 10) : IRequest<WorstIndustriesDataDto>;
public record GetSectorPerformanceQuery(string[] Countries, int Offset = 0, int First = 10) : IRequest<SectorPerformanceDataDto>;
public record GetMapPerformanceQuery : IRequest<IReadOnlyList<TreeMapDto>>;

public class GetIndicesHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetIndicesQuery, IndicePerformanceDataDto>
{
    public async Task<IndicePerformanceDataDto> Handle(GetIndicesQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        var data = snapshot?.IndicesPerformance ?? new IndicePerformanceDataDto([]);
        return MarketSnapshotReader.Page(data, data.Items, null, request.Offset, request.First,
            (items, pagination) => data with { Items = items, Pagination = pagination });
    }
}

public class GetTopNewsHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetTopNewsQuery, TopNewsDataDto>
{
    public async Task<TopNewsDataDto> Handle(GetTopNewsQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        var data = snapshot?.TopNews ?? new TopNewsDataDto([]);
        return MarketSnapshotReader.Page(data, data.Items, request.Countries, request.Offset, request.First,
            (items, pagination) => data with { Items = items, Pagination = pagination }, x => x.Country);
    }
}

public class GetGainersHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetGainersQuery, GainersDataDto>
{
    public async Task<GainersDataDto> Handle(GetGainersQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        var data = snapshot?.Gainers.TryGetValue(request.Period, out var value) == true ? value : new GainersDataDto([]);
        return MarketSnapshotReader.Page(data, data.Items, request.Countries, request.Offset, request.First,
            (items, pagination) => data with { Items = items, Pagination = pagination }, x => x.Country);
    }
}

public class GetLosersHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetLosersQuery, LosersDataDto>
{
    public async Task<LosersDataDto> Handle(GetLosersQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        var data = snapshot?.Losers.TryGetValue(request.Period, out var value) == true ? value : new LosersDataDto([]);
        return MarketSnapshotReader.Page(data, data.Items, request.Countries, request.Offset, request.First,
            (items, pagination) => data with { Items = items, Pagination = pagination }, x => x.Country);
    }
}

public class GetTopIndustriesHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetTopIndustriesQuery, TopIndustriesDataDto>
{
    public async Task<TopIndustriesDataDto> Handle(GetTopIndustriesQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        var data = snapshot?.TopIndustries.TryGetValue(request.Period, out var value) == true ? value : new TopIndustriesDataDto([]);
        return MarketSnapshotReader.Page(data, data.Items, request.Countries, request.Offset, request.First,
            (items, pagination) => data with { Items = items, Pagination = pagination }, x => x.Country);
    }
}

public class GetWorstIndustriesHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetWorstIndustriesQuery, WorstIndustriesDataDto>
{
    public async Task<WorstIndustriesDataDto> Handle(GetWorstIndustriesQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        var data = snapshot?.WorstIndustries.TryGetValue(request.Period, out var value) == true ? value : new WorstIndustriesDataDto([]);
        return MarketSnapshotReader.Page(data, data.Items, request.Countries, request.Offset, request.First,
            (items, pagination) => data with { Items = items, Pagination = pagination }, x => x.Country);
    }
}

public class GetSectorPerformanceHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetSectorPerformanceQuery, SectorPerformanceDataDto>
{
    public async Task<SectorPerformanceDataDto> Handle(GetSectorPerformanceQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        var data = snapshot?.SectorPerformance ?? new SectorPerformanceDataDto([]);
        return MarketSnapshotReader.Page(data, data.Items, request.Countries, request.Offset, request.First,
            (items, pagination) => data with { Items = items, Pagination = pagination }, x => x.Country);
    }
}

public class GetMapPerformanceHandler(MarketWizardContext db, IMarketSnapshotCache cache) : IRequestHandler<GetMapPerformanceQuery, IReadOnlyList<TreeMapDto>>
{
    public async Task<IReadOnlyList<TreeMapDto>> Handle(GetMapPerformanceQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await MarketSnapshotReader.ReadAsync(db, cache, cancellationToken);
        return snapshot?.MapPerformance ?? [];
    }
}

internal static class MarketSnapshotReader
{
    public static async Task<MarketSnapshot?> ReadAsync(
        MarketWizardContext db,
        IMarketSnapshotCache cache,
        CancellationToken cancellationToken)
    {
        var live = await cache.GetAsync(cancellationToken);
        if (live is not null) return live;
        var row = await db.CronJobs.AsNoTracking()
            .OrderByDescending(x => x.Date).FirstOrDefaultAsync(cancellationToken);
        if (row is null) return null;
        return new MarketSnapshot(
            Read<TopNewsDataDto>(row.TopNews) ?? new TopNewsDataDto([]),
            Read<IndicePerformanceDataDto>(row.IndexPerformance) ?? new IndicePerformanceDataDto([]),
            Read<SectorPerformanceDataDto>(row.SectorPerformance) ?? new SectorPerformanceDataDto([]),
            Read<List<TreeMapDto>>(row.MapPerformance) ?? [],
            Read<Dictionary<string, TopIndustriesDataDto>>(row.TopIndustries) ?? new(),
            Read<Dictionary<string, WorstIndustriesDataDto>>(row.WorstIndustries) ?? new(),
            Read<Dictionary<string, GainersDataDto>>(row.Gainers) ?? new(),
            Read<Dictionary<string, LosersDataDto>>(row.Losers) ?? new());
    }

    public static T Page<T, TItem>(
        T data,
        IReadOnlyList<TItem> items,
        IReadOnlyList<string>? countries,
        int offset,
        int first,
        Func<List<TItem>, PaginationMetadata, T> withPage,
        Func<TItem, string?>? country = null)
    {
        var selected = countries is { Count: > 0 }
            ? new HashSet<string>(countries.Select(CleanCountry), StringComparer.OrdinalIgnoreCase)
            : null;
        var filtered = selected is null || country is null
            ? items.ToList()
            : items.Where(x => country(x) is { } value && selected.Contains(CleanCountry(value))).ToList();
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

    private static T? Read<T>(string? json) => json is null ? default : JsonSerializer.Deserialize<T>(json);
    private static string CleanCountry(string country) => country.Trim();
}