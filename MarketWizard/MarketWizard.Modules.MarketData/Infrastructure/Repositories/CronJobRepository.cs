using System.Text.Json;
using System.Text.Json.Nodes;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;

namespace MarketWizard.Modules.MarketData.Infrastructure.Repositories;

public class CronJobRepository(MarketWizardContext context) : ICronJobRepository
{
    public async Task SaveAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await context.CronJobs.AddAsync(new CronJob
        {
            Id = Guid.NewGuid(),
            Date = DateTime.UtcNow,
            TopNews = JsonSerializer.Serialize(snapshot.TopNews),
            IndexPerformance = JsonSerializer.Serialize(snapshot.IndicesPerformance),
            SectorPerformance = JsonSerializer.Serialize(snapshot.SectorPerformance),
            MapPerformance = JsonSerializer.Serialize(snapshot.MapPerformance),
            TopIndustries = JsonSerializer.Serialize(snapshot.TopIndustries),
            WorstIndustries = JsonSerializer.Serialize(snapshot.WorstIndustries),
            Gainers = JsonSerializer.Serialize(snapshot.Gainers),
            Losers = JsonSerializer.Serialize(snapshot.Losers),
        }, cancellationToken);
        
        await context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<TopNewsDataDto> FetchTopNews(IReadOnlyList<string>? countries = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var json = await ReadFilteredSnapshotAsync("TopNews", null, countries, offset, first, cancellationToken);
        return ReadPage(json, static result => JsonSerializer.Deserialize<TopNewsDataDto>(result),
            static (data, pagination) => data with { Pagination = pagination },
            new TopNewsDataDto([]));
    }

    public async Task<IndicePerformanceDataDto> FetchIndicesPerformance(
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var json = await ReadFilteredSnapshotAsync("IndexPerformance", null, null, offset, first, cancellationToken);
        return ReadPage(json, static result => JsonSerializer.Deserialize<IndicePerformanceDataDto>(result),
            static (data, pagination) => data with { Pagination = pagination },
            new IndicePerformanceDataDto([]));
    }

    public async Task<SectorPerformanceDataDto> FetchSectorPerformance(IReadOnlyList<string> countries,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var json = await ReadFilteredSnapshotAsync("SectorPerformance", null, countries, offset, first, cancellationToken);
        return ReadPage(json, static result => JsonSerializer.Deserialize<SectorPerformanceDataDto>(result),
            static (data, pagination) => data with { Pagination = pagination },
            new SectorPerformanceDataDto([]));
    }

    public async Task<IReadOnlyList<TreeMapDto>> FetchMapPerformance(CancellationToken cancellationToken = default) =>
        Read<List<TreeMapDto>>((await Latest(cancellationToken))?.MapPerformance) ?? [];

    public async Task<TopIndustriesDataDto> FetchTopIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var json = await ReadFilteredSnapshotAsync("TopIndustries", string.IsNullOrWhiteSpace(period) ? "1" : period, countries, offset, first, cancellationToken);
        return ReadPage(json, static result => JsonSerializer.Deserialize<TopIndustriesDataDto>(result),
            static (data, pagination) => data with { Pagination = pagination },
            new TopIndustriesDataDto([]));
    }

    public async Task<WorstIndustriesDataDto> FetchWorstIndustries(IReadOnlyList<string> countries, string period,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var json = await ReadFilteredSnapshotAsync("WorstIndustries", string.IsNullOrWhiteSpace(period) ? "1" : period, countries, offset, first, cancellationToken);
        return ReadPage(json, static result => JsonSerializer.Deserialize<WorstIndustriesDataDto>(result),
            static (data, pagination) => data with { Pagination = pagination },
            new WorstIndustriesDataDto([]));
    }

    public async Task<GainersDataDto> FetchGainers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var json = await ReadFilteredSnapshotAsync("Gainers", string.IsNullOrWhiteSpace(period) ? "1" : period, countries, offset, first, cancellationToken);
        return ReadPage(json, static result => JsonSerializer.Deserialize<GainersDataDto>(result),
            static (data, pagination) => data with { Pagination = pagination },
            new GainersDataDto([]));
    }

    public async Task<LosersDataDto> FetchLosers(IReadOnlyList<string> countries, string? period = null,
        CancellationToken cancellationToken = default, int offset = 0, int first = 10)
    {
        var json = await ReadFilteredSnapshotAsync("Losers", string.IsNullOrWhiteSpace(period) ? "1" : period, countries, offset, first, cancellationToken);
        return ReadPage(json, static result => JsonSerializer.Deserialize<LosersDataDto>(result),
            static (data, pagination) => data with { Pagination = pagination },
            new LosersDataDto([]));
    }

    private Task<CronJob?> Latest(CancellationToken cancellationToken) =>
        context.CronJobs.AsNoTracking().OrderByDescending(x => x.Date).FirstOrDefaultAsync(cancellationToken);

    private async Task<string?> ReadFilteredSnapshotAsync(
        string column,
        string? period,
        IReadOnlyList<string>? countries,
        int offset,
        int first,
        CancellationToken cancellationToken)
    {
        if (context.Database.ProviderName != "Npgsql.EntityFrameworkCore.PostgreSQL")
            return await ReadFilteredSnapshotFallbackAsync(column, period, countries, offset, first, cancellationToken);

        await context.Database.OpenConnectionAsync(cancellationToken);
        await using var command = (NpgsqlCommand)((NpgsqlConnection)context.Database.GetDbConnection()).CreateCommand();
        command.CommandText = """
            WITH latest AS (
                SELECT "{0}" AS snapshot
                FROM "CronJobs"
                WHERE "{0}" IS NOT NULL
                ORDER BY "Date" DESC
                LIMIT 1
            ),
            period_snapshot AS (
                SELECT CASE
                    WHEN @period IS NULL THEN snapshot
                    ELSE snapshot -> @period
                END AS snapshot
                FROM latest
            ),
            filtered AS (
                SELECT CASE
                    WHEN @countries IS NULL THEN snapshot
                    ELSE jsonb_set(
                        snapshot,
                        '{Items}',
                        COALESCE((
                            SELECT jsonb_agg(item)
                            FROM jsonb_array_elements(COALESCE(snapshot -> 'Items', snapshot -> 'items', '[]'::jsonb)) item
                            WHERE lower(COALESCE(item ->> 'Country', item ->> 'country', '')) = ANY(@countries)
                        ), '[]'::jsonb),
                        true
                    )
                END AS result
                FROM period_snapshot
            ),
            counted AS (
                SELECT result,
                    jsonb_array_length(COALESCE(result -> 'Items', result -> 'items', '[]'::jsonb)) AS total_count
                FROM filtered
            )
            SELECT jsonb_build_object(
                'snapshot',
                CASE
                    WHEN result IS NULL THEN NULL
                    ELSE jsonb_set(
                        result,
                        '{Items}',
                        COALESCE((
                            SELECT jsonb_agg(item)
                            FROM (
                                SELECT item
                                FROM jsonb_array_elements(COALESCE(result -> 'Items', result -> 'items', '[]'::jsonb))
                                    WITH ORDINALITY AS elements(item, ordinal)
                                WHERE ordinal > @offset
                                ORDER BY ordinal
                                LIMIT @first
                            ) page_items
                        ), '[]'::jsonb),
                        true
                    )
                END,
                'totalCount', COALESCE(total_count, 0),
                'offset', @offset,
                'first', @first
            )::text
            FROM counted;
            """.Replace("{0}", column);
        command.Parameters.Add(new NpgsqlParameter("period", NpgsqlDbType.Text)
        {
            Value = string.IsNullOrWhiteSpace(period) ? DBNull.Value : period.Trim()
        });
        command.Parameters.Add(new NpgsqlParameter("countries", NpgsqlDbType.Array | NpgsqlDbType.Text)
        {
            Value = countries is { Count: > 0 }
                ? countries.Select(x => x.Trim().ToLowerInvariant()).ToArray()
                : DBNull.Value
        });
        command.Parameters.Add(new NpgsqlParameter("offset", NpgsqlDbType.Integer) { Value = Math.Max(0, offset) });
        command.Parameters.Add(new NpgsqlParameter("first", NpgsqlDbType.Integer) { Value = Math.Clamp(first, 1, 100) });

        try
        {
            return (string?)await command.ExecuteScalarAsync(cancellationToken);
        }
        finally
        {
            await context.Database.CloseConnectionAsync();
        }
    }

    private async Task<string?> ReadFilteredSnapshotFallbackAsync(
        string column,
        string? period,
        IReadOnlyList<string>? countries,
        int offset,
        int first,
        CancellationToken cancellationToken)
    {
        var snapshot = await Latest(cancellationToken);
        var json = column switch
        {
            "TopNews" => snapshot?.TopNews,
            "IndexPerformance" => snapshot?.IndexPerformance,
            "SectorPerformance" => snapshot?.SectorPerformance,
            "MapPerformance" => snapshot?.MapPerformance,
            "Gainers" => snapshot?.Gainers,
            "Losers" => snapshot?.Losers,
            "TopIndustries" => snapshot?.TopIndustries,
            "WorstIndustries" => snapshot?.WorstIndustries,
            _ => null
        };

        if (json is null)
            return null;

        if (period is null)
            return CreatePageJson(FilterJson(json, countries), offset, first);

        var values = Read<Dictionary<string, JsonElement>>(json);
        if (values is null)
            return null;

        var key = string.IsNullOrWhiteSpace(period) ? "1" : period.Trim();
        return values.TryGetValue(key, out var value)
            ? CreatePageJson(FilterJson(value.GetRawText(), countries), offset, first)
            : null;
    }

    private static string FilterJson(string json, IReadOnlyList<string>? countries)
    {
        if (countries is null || countries.Count == 0)
            return json;

        var root = JsonNode.Parse(json)?.AsObject();
        if (root is null)
            return json;

        var itemsName = root.ContainsKey("Items") ? "Items"
            : root.ContainsKey("items") ? "items"
            : null;
        if (itemsName is null)
            return json;

        var selected = new HashSet<string>(countries, StringComparer.OrdinalIgnoreCase);
        var filtered = new JsonArray();
        foreach (var item in root[itemsName]?.AsArray() ?? [])
        {
            if (item is null)
                continue;

            var itemObject = item.AsObject();
            var country = itemObject.ContainsKey("Country")
                ? itemObject["Country"]?.GetValue<string>()
                : itemObject.ContainsKey("country")
                    ? itemObject["country"]?.GetValue<string>()
                    : null;
            if (country is not null && selected.Contains(country))
                filtered.Add(JsonNode.Parse(item.ToJsonString()));
        }

        root[itemsName] = filtered;
        return root.ToJsonString();
    }

    private static string CreatePageJson(string json, int offset, int first)
    {
        JsonObject? root;
        try
        {
            root = JsonNode.Parse(json)?.AsObject();
        }
        catch (JsonException ex)
        {
            throw new JsonException("Invalid snapshot JSON.", ex);
        }
        if (root is null)
            return JsonSerializer.Serialize(new { snapshot = (object?)null, totalCount = 0, offset, first });

        var itemsName = root.ContainsKey("Items") ? "Items"
            : root.ContainsKey("items") ? "items"
            : null;
        if (itemsName is null)
            return JsonSerializer.Serialize(new { snapshot = (object?)root, totalCount = 0, offset, first });

        var items = root[itemsName]?.AsArray() ?? [];
        var totalCount = items.Count;
        var safeOffset = Math.Max(0, offset);
        var safeFirst = Math.Clamp(first, 1, 100);
        var page = new JsonArray();
        for (var index = safeOffset; index < Math.Min(safeOffset + safeFirst, totalCount); index++)
            page.Add(JsonNode.Parse(items[index]!.ToJsonString()));
        root[itemsName] = page;

        return JsonSerializer.Serialize(new
        {
            snapshot = root,
            totalCount,
            offset = safeOffset,
            first = safeFirst
        });
    }

    private T ReadPage<T>(
        string? wrappedJson,
        Func<string, T?> deserialize,
        Func<T, PaginationMetadata, T> withPagination,
        T empty) where T : class
    {
        if (string.IsNullOrWhiteSpace(wrappedJson))
            return empty;

        using var document = JsonDocument.Parse(wrappedJson);
        var root = document.RootElement;
        var snapshotJson = root.TryGetProperty("snapshot", out var snapshot)
            && snapshot.ValueKind != JsonValueKind.Null
                ? snapshot.GetRawText()
                : "{}";
        var data = deserialize(snapshotJson);
        if (data is null)
            data = empty;

        var offset = root.TryGetProperty("offset", out var offsetElement)
            ? offsetElement.GetInt32()
            : 0;
        var first = root.TryGetProperty("first", out var firstElement)
            ? firstElement.GetInt32()
            : 10;
        var totalCount = root.TryGetProperty("totalCount", out var totalElement)
            ? totalElement.GetInt32()
            : data is not null
                ? 0
                : 0;
        var nextOffset = offset + first;
        var hasNextPage = nextOffset < totalCount;
        var endCursor = hasNextPage
            ? Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(nextOffset.ToString()))
            : null;
        var pagination = new PaginationMetadata(offset, first, totalCount, hasNextPage, endCursor);
        return withPagination(data ?? empty, pagination);
    }

    private static T? Read<T>(string? json) => json is null ? default : JsonSerializer.Deserialize<T>(json);

    private static T? Period<T>(string? json, string? period) where T : class
    {
        var values = Read<Dictionary<string, T>>(json);
        var key = string.IsNullOrWhiteSpace(period) ? "1" : period.Trim();
        return values is not null && values.TryGetValue(key, out var value) ? value : null;
    }

    private static List<T> Filter<T>(IEnumerable<T> items, IReadOnlyList<string>? countries, Func<T, string?> country)
    {
        if (countries is null || countries.Count == 0)
            return items.ToList();

        var selected = new HashSet<string>(countries, StringComparer.OrdinalIgnoreCase);
        return items.Where(item => country(item) is { } value && selected.Contains(value)).ToList();
    }
}