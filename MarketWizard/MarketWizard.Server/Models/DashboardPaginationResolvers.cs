using MarketWizard.Contracts.Models;

namespace MarketWizard.Server.Models;

public record DashboardPageInfo(bool HasNextPage, string? EndCursor);
public record DashboardConnection<T>(IReadOnlyList<T> Nodes, DashboardPageInfo PageInfo);

[ExtendObjectType(typeof(IndicePerformanceDataDto))]
public sealed class DashboardIndicesPagination
{
    public DashboardConnection<IndicePerformanceDto> GetIndicesConnection(
        [Parent] IndicePerformanceDataDto snapshot,
        int first = 10,
        string? after = null)
        => DashboardPagination.CreateConnection(snapshot.Items, snapshot.Pagination);
}

[ExtendObjectType(typeof(TopNewsDataDto))]
public sealed class DashboardNewsPagination
{
    public DashboardConnection<TopNewsDto> GetNewsConnection(
        [Parent] TopNewsDataDto snapshot,
        int first = 10,
        string? after = null)
        => DashboardPagination.CreateConnection(snapshot.Items, snapshot.Pagination);
}

[ExtendObjectType(typeof(SectorPerformanceDataDto))]
public sealed class DashboardSectorPagination
{
    public DashboardConnection<SectorPerformanceDto> GetSectorsConnection(
        [Parent] SectorPerformanceDataDto snapshot,
        int first = 10,
        string? after = null)
        => DashboardPagination.CreateConnection(snapshot.Items, snapshot.Pagination);
}

[ExtendObjectType(typeof(GainersDataDto))]
public sealed class DashboardGainersPagination
{
    public DashboardConnection<GainersDto> GetGainersConnection(
        [Parent] GainersDataDto snapshot,
        int first = 10,
        string? after = null)
        => DashboardPagination.CreateConnection(snapshot.Items, snapshot.Pagination, first, after);
}

[ExtendObjectType(typeof(LosersDataDto))]
public sealed class DashboardLosersPagination
{
    public DashboardConnection<LosersDto> GetLosersConnection(
        [Parent] LosersDataDto snapshot,
        int first = 10,
        string? after = null)
        => DashboardPagination.CreateConnection(snapshot.Items, snapshot.Pagination);
}

[ExtendObjectType(typeof(TopIndustriesDataDto))]
public sealed class DashboardTopIndustriesPagination
{
    public DashboardConnection<TopIndustriesDto> GetTopIndustriesConnection(
        [Parent] TopIndustriesDataDto snapshot,
        int first = 10,
        string? after = null)
        => DashboardPagination.CreateConnection(snapshot.Items, snapshot.Pagination);
}

[ExtendObjectType(typeof(WorstIndustriesDataDto))]
public sealed class DashboardWorstIndustriesPagination
{
    public DashboardConnection<WorstIndustriesDto> GetWorstIndustriesConnection(
        [Parent] WorstIndustriesDataDto snapshot,
        int first = 10,
        string? after = null)
        => DashboardPagination.CreateConnection(snapshot.Items, snapshot.Pagination);
}

public static class DashboardPagination
{
    public static DashboardConnection<T> CreateConnection<T>(
        IReadOnlyList<T> nodes,
        PaginationMetadata? pagination)
    {
        var endCursor = pagination?.EndCursor;
        var pageInfo = new DashboardPageInfo(pagination?.HasNextPage ?? false, endCursor);
        return new DashboardConnection<T>(nodes, pageInfo);
    }

    public static DashboardConnection<T> CreateConnection<T>(
        IReadOnlyList<T> nodes,
        PaginationMetadata? pagination,
        int first,
        string? after)
    {
        if (pagination is not null)
            return CreateConnection(nodes, pagination);

        var offset = DecodeOffset(after);
        var safeFirst = Math.Clamp(first, 1, 100);
        var page = nodes.Skip(offset).Take(safeFirst).ToList();
        var nextOffset = offset + safeFirst;
        var hasNext = nextOffset < nodes.Count;
        var endCursor = hasNext
            ? Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(nextOffset.ToString()))
            : null;
        return new DashboardConnection<T>(
            page,
            new DashboardPageInfo(hasNext, endCursor));
    }

    private static int DecodeOffset(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
            return 0;
        try
        {
            var offset = int.Parse(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(cursor)));
            return Math.Max(0, offset);
        }
        catch
        {
            return 0;
        }
    }
}