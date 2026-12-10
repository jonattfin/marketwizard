using MarketWizard.Contracts.Models;

namespace MarketWizard.Server.Models;

[ExtendObjectType(typeof(IndicePerformanceDataDto))]
public sealed class DashboardIndicesPagination
{
    [UsePaging]
    public IEnumerable<IndicePerformanceDto> GetIndicesConnection([Parent] IndicePerformanceDataDto snapshot) => snapshot.Items;
}

[ExtendObjectType(typeof(TopNewsDataDto))]
public sealed class DashboardNewsPagination
{
    [UsePaging]
    public IEnumerable<TopNewsDto> GetNewsConnection([Parent] TopNewsDataDto snapshot) => snapshot.Items;
}

[ExtendObjectType(typeof(SectorPerformanceDataDto))]
public sealed class DashboardSectorPagination
{
    [UsePaging]
    public IEnumerable<SectorPerformanceDto> GetSectorsConnection([Parent] SectorPerformanceDataDto snapshot) => snapshot.Items;
}

[ExtendObjectType(typeof(GainersDataDto))]
public sealed class DashboardGainersPagination
{
    [UsePaging]
    public IEnumerable<GainersDto> GetGainersConnection([Parent] GainersDataDto snapshot) => snapshot.Items;
}

[ExtendObjectType(typeof(LosersDataDto))]
public sealed class DashboardLosersPagination
{
    [UsePaging]
    public IEnumerable<LosersDto> GetLosersConnection([Parent] LosersDataDto snapshot) => snapshot.Items;
}

[ExtendObjectType(typeof(TopIndustriesDataDto))]
public sealed class DashboardTopIndustriesPagination
{
    [UsePaging]
    public IEnumerable<TopIndustriesDto> GetTopIndustriesConnection([Parent] TopIndustriesDataDto snapshot) => snapshot.Items;
}

[ExtendObjectType(typeof(WorstIndustriesDataDto))]
public sealed class DashboardWorstIndustriesPagination
{
    [UsePaging]
    public IEnumerable<WorstIndustriesDto> GetWorstIndustriesConnection([Parent] WorstIndustriesDataDto snapshot) => snapshot.Items;
}