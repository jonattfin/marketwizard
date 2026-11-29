using System.Security.Claims;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MarketWizard.Server.Extensions;

public static class WatchlistEndpoints
{
    public static void MapWatchlistEndpoints(this RouteGroupBuilder api)
    {
        var watchlists = api.MapGroup("watchlists").RequireAuthorization();

        watchlists.MapGet("", async Task<IResult> (
            ClaimsPrincipal principal,
            MarketWizardContext db,
            CancellationToken cancellationToken) =>
        {
            var userId = GetUserId(principal);
            var lists = await db.Watchlists.AsNoTracking()
                .Where(list => list.UserId == userId)
                .Include(list => list.Items)
                .ThenInclude(item => item.EtfFund)
                .OrderBy(list => list.CreatedAt)
                .ToListAsync(cancellationToken);
            return Results.Ok(lists.Select(ToResponse).ToArray());
        });

        watchlists.MapGet("{id:guid}", async Task<IResult> (
            Guid id,
            ClaimsPrincipal principal,
            MarketWizardContext db,
            CancellationToken cancellationToken) =>
        {
            var list = await db.Watchlists.AsNoTracking()
                .Where(item => item.Id == id && item.UserId == GetUserId(principal))
                .Include(item => item.Items)
                .ThenInclude(item => item.EtfFund)
                .SingleOrDefaultAsync(cancellationToken);
            return list is null ? Results.NotFound() : Results.Ok(ToResponse(list));
        });

        watchlists.MapPost("", async Task<IResult> (
            WatchlistNameRequest request,
            ClaimsPrincipal principal,
            MarketWizardContext db,
            CancellationToken cancellationToken) =>
        {
            var name = request.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                return Results.BadRequest(new { error = "Watchlist name must contain 1 to 100 characters." });

            var list = new Watchlist { UserId = GetUserId(principal), Name = name };
            db.Watchlists.Add(list);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/watchlists/{list.Id}", ToResponse(list));
        });

        watchlists.MapPut("{id:guid}", async Task<IResult> (
            Guid id,
            WatchlistNameRequest request,
            ClaimsPrincipal principal,
            MarketWizardContext db,
            CancellationToken cancellationToken) =>
        {
            var name = request.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                return Results.BadRequest(new { error = "Watchlist name must contain 1 to 100 characters." });

            var list = await db.Watchlists.Include(item => item.Items)
                .ThenInclude(item => item.EtfFund)
                .SingleOrDefaultAsync(
                    item => item.Id == id && item.UserId == GetUserId(principal),
                    cancellationToken);
            if (list is null) return Results.NotFound();

            list.Name = name;
            await db.SaveChangesAsync(cancellationToken);
            return Results.Ok(ToResponse(list));
        });

        watchlists.MapDelete("{id:guid}", async Task<IResult> (
            Guid id,
            ClaimsPrincipal principal,
            MarketWizardContext db,
            CancellationToken cancellationToken) =>
        {
            var list = await db.Watchlists.SingleOrDefaultAsync(
                item => item.Id == id && item.UserId == GetUserId(principal),
                cancellationToken);
            if (list is null) return Results.NotFound();

            db.Watchlists.Remove(list);
            await db.SaveChangesAsync(cancellationToken);
            return Results.NoContent();
        });

        watchlists.MapPost("{id:guid}/items", async Task<IResult> (
            Guid id,
            AddWatchlistItemRequest request,
            ClaimsPrincipal principal,
            MarketWizardContext db,
            CancellationToken cancellationToken) =>
        {
            var list = await db.Watchlists.SingleOrDefaultAsync(
                item => item.Id == id && item.UserId == GetUserId(principal),
                cancellationToken);
            if (list is null) return Results.NotFound();
            if (request.Isin <= 0 || string.IsNullOrWhiteSpace(request.Theme))
                return Results.BadRequest(new { error = "A valid ETF theme and ISIN are required." });

            var fund = await db.EtfFunds.AsNoTracking()
                .Where(item => item.Isin == request.Isin && item.EtfTheme.Theme == request.Theme)
                .Select(item => new { item.EtfThemeId, item.Isin, item.Name })
                .SingleOrDefaultAsync(cancellationToken);
            if (fund is null) return Results.NotFound(new { error = "The ETF was not found in this theme." });

            var duplicate = await db.WatchlistItems.AnyAsync(
                item => item.WatchlistId == list.Id && item.EtfThemeId == fund.EtfThemeId && item.Isin == fund.Isin,
                cancellationToken);
            if (duplicate) return Results.Conflict(new { error = "This ETF is already in the watchlist." });

            var watchlistItem = new WatchlistItem
            {
                WatchlistId = list.Id,
                EtfThemeId = fund.EtfThemeId,
                Isin = fund.Isin
            };
            db.WatchlistItems.Add(watchlistItem);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: "IX_WatchlistItems_WatchlistId_EtfThemeId_Isin"
                })
            {
                return Results.Conflict(new { error = "This ETF is already in the watchlist." });
            }

            return Results.Created(
                $"/api/watchlists/{list.Id}/items/{watchlistItem.Id}",
                new WatchlistItemResponse(watchlistItem.Id, fund.Isin, fund.Name, fund.EtfThemeId));
        });

        watchlists.MapDelete("{id:guid}/items/{itemId:guid}", async Task<IResult> (
            Guid id,
            Guid itemId,
            ClaimsPrincipal principal,
            MarketWizardContext db,
            CancellationToken cancellationToken) =>
        {
            var item = await db.WatchlistItems.SingleOrDefaultAsync(
                value => value.Id == itemId && value.WatchlistId == id && value.Watchlist.UserId == GetUserId(principal),
                cancellationToken);
            if (item is null) return Results.NotFound();

            db.WatchlistItems.Remove(item);
            await db.SaveChangesAsync(cancellationToken);
            return Results.NoContent();
        });
    }

    private static Guid GetUserId(ClaimsPrincipal principal) =>
        Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static WatchlistResponse ToResponse(Watchlist list) => new(
        list.Id,
        list.Name,
        list.Items.OrderBy(item => item.AddedAt)
            .Select(item => new WatchlistItemResponse(item.Id, item.Isin, item.EtfFund.Name, item.EtfThemeId))
            .ToArray());

    public sealed record WatchlistNameRequest(string? Name);
    public sealed record AddWatchlistItemRequest(string? Theme, long Isin);
    public sealed record WatchlistResponse(Guid Id, string Name, IReadOnlyList<WatchlistItemResponse> Items);
    public sealed record WatchlistItemResponse(Guid Id, long Isin, string Name, int ThemeId)
    {
        public string Ticker => Isin.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}