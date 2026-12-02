using HotChocolate;
using MarketWizard.Contracts.Models;

namespace MarketWizard.Server.Models;

[ExtendObjectType(typeof(LazyPortfolioDto))]
public class LazyPortfolioDetailResolvers
{
    [UsePaging(IncludeTotalCount = true)]
    public IEnumerable<LazyPortfolioItemDto> GetHoldingsConnection([Parent] LazyPortfolioDto portfolio) =>
        portfolio.Items;
}