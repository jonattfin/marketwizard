namespace MarketWizard.Server.Models;

[ExtendObjectType(typeof(WatchlistResponse))]
public sealed class WatchlistItemsTypeExtension
{
    [UsePaging(IncludeTotalCount = true)]
    public IEnumerable<WatchlistItemResponse> GetItemsConnection([Parent] WatchlistResponse watchlist) =>
        watchlist.Items;
}