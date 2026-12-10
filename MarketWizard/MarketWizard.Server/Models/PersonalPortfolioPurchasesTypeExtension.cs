using HotChocolate;

namespace MarketWizard.Server.Models;

[ExtendObjectType(typeof(PersonalPortfolioResponse))]
public sealed class PersonalPortfolioPurchasesTypeExtension
{
    [UsePaging(IncludeTotalCount = true)]
    public IEnumerable<PortfolioEtfPurchaseResponse> GetPurchasesConnection(
        [Parent] PersonalPortfolioResponse portfolio) => portfolio.Purchases;
}
