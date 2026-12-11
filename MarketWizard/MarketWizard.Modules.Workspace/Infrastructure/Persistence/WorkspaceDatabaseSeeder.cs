using MarketWizard.Contracts.Initialization;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Workspace.Infrastructure.Persistence;

public sealed class WorkspaceDatabaseSeeder(
    MarketWizardContext context,
    IAccountPasswordHasher passwordHasher) : IDatabaseSeeder
{
    private static readonly Guid JohnId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid JaneId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedUserAsync(
            JohnId,
            "john",
            "john@example.com",
            "john-watchlist",
            "John Portfolio",
            cancellationToken);
        await SeedUserAsync(
            JaneId,
            "jane",
            "jane@example.com",
            "jane-watchlist",
            "Jane Portfolio",
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedUserAsync(
        Guid userId,
        string name,
        string email,
        string watchlistName,
        string portfolioName,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.ToUpperInvariant();
        var user = await context.UserAccounts
            .SingleOrDefaultAsync(account => account.NormalizedEmail == normalizedEmail, cancellationToken);

        if (user is null)
        {
            user = new UserAccount
            {
                Id = userId,
                Email = email,
                NormalizedEmail = normalizedEmail,
                PasswordHash = passwordHasher.Hash(email, "Password123!")
            };
            context.UserAccounts.Add(user);
            await context.SaveChangesAsync(cancellationToken);
        }

        var watchlist = await context.Watchlists
            .SingleOrDefaultAsync(item => item.UserId == user.Id && item.Name == watchlistName, cancellationToken);
        if (watchlist is null)
        {
            watchlist = new Watchlist
            {
                Id = Guid.Parse(name == "john"
                    ? "aaaaaaaa-1111-1111-1111-111111111111"
                    : "bbbbbbbb-2222-2222-2222-222222222222"),
                UserId = user.Id,
                Name = watchlistName
            };
            context.Watchlists.Add(watchlist);
            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.WatchlistStocks.AnyAsync(
                item => item.WatchlistId == watchlist.Id && item.StockSymbol == "AAPL",
                cancellationToken))
        {
            context.WatchlistStocks.Add(new WatchlistStock
            {
                WatchlistId = watchlist.Id,
                StockSymbol = "AAPL"
            });
        }

        if (!await context.WatchlistEtfs.AnyAsync(
                item => item.WatchlistId == watchlist.Id &&
                        item.EtfThemeId == 4 &&
                        item.Isin == 1,
                cancellationToken))
        {
            context.WatchlistEtfs.Add(new WatchlistEtf
            {
                WatchlistId = watchlist.Id,
                EtfThemeId = 4,
                Isin = 1
            });
        }

        if (!await context.WatchlistLazyPortfolios.AnyAsync(
                item => item.WatchlistId == watchlist.Id && item.LazyPortfolioId == 1,
                cancellationToken))
        {
            context.WatchlistLazyPortfolios.Add(new WatchlistLazyPortfolio
            {
                WatchlistId = watchlist.Id,
                LazyPortfolioId = 1
            });
        }

        var portfolio = await context.PersonalPortfolios
            .SingleOrDefaultAsync(item => item.UserId == user.Id && item.Name == portfolioName, cancellationToken);
        if (portfolio is null)
        {
            portfolio = new PersonalPortfolio
            {
                Id = Guid.Parse(name == "john"
                    ? "cccccccc-1111-1111-1111-111111111111"
                    : "dddddddd-2222-2222-2222-222222222222"),
                UserId = user.Id,
                Name = portfolioName
            };
            context.PersonalPortfolios.Add(portfolio);
            await context.SaveChangesAsync(cancellationToken);
        }

        await SeedEtfPurchasesAsync(portfolio.Id, cancellationToken);
        await SeedStockPurchasesAsync(portfolio.Id, cancellationToken);
    }

    private async Task SeedEtfPurchasesAsync(Guid portfolioId, CancellationToken cancellationToken)
    {
        (int ThemeId, long Isin, decimal Price, decimal Shares)[] purchases =
        [
            (4, 1, 25.50m, 4m)
        ];

        var oldSeedPurchase = await context.PortfolioEtfPurchases
            .SingleOrDefaultAsync(
                item => item.PortfolioId == portfolioId &&
                        item.EtfThemeId == 4 &&
                        item.Isin == 2 &&
                        item.PricePerShare == 18.75m &&
                        item.Shares == 6m,
                cancellationToken);
        if (oldSeedPurchase is not null)
            context.PortfolioEtfPurchases.Remove(oldSeedPurchase);

        foreach (var purchase in purchases)
        {
            if (!await context.PortfolioEtfPurchases.AnyAsync(
                    item => item.PortfolioId == portfolioId &&
                            item.EtfThemeId == purchase.ThemeId &&
                            item.Isin == purchase.Isin,
                    cancellationToken))
            {
                context.PortfolioEtfPurchases.Add(new PortfolioEtfPurchase
                {
                    PortfolioId = portfolioId,
                    EtfThemeId = purchase.ThemeId,
                    Isin = purchase.Isin,
                    PricePerShare = purchase.Price,
                    Shares = purchase.Shares
                });
            }
        }
    }

    private async Task SeedStockPurchasesAsync(Guid portfolioId, CancellationToken cancellationToken)
    {
        (string Symbol, decimal Price, decimal Shares)[] purchases =
        [
            ("AAPL", 210.00m, 3m)
        ];

        var oldSeedPurchase = await context.PortfolioStockPurchases
            .SingleOrDefaultAsync(
                item => item.PortfolioId == portfolioId &&
                        item.StockSymbol == "MSFT" &&
                        item.PricePerShare == 480m &&
                        item.Shares == 2m,
                cancellationToken);
        if (oldSeedPurchase is not null)
            context.PortfolioStockPurchases.Remove(oldSeedPurchase);

        foreach (var purchase in purchases)
        {
            if (!await context.PortfolioStockPurchases.AnyAsync(
                    item => item.PortfolioId == portfolioId &&
                            item.StockSymbol == purchase.Symbol,
                    cancellationToken))
            {
                context.PortfolioStockPurchases.Add(new PortfolioStockPurchase
                {
                    PortfolioId = portfolioId,
                    StockSymbol = purchase.Symbol,
                    PricePerShare = purchase.Price,
                    Shares = purchase.Shares
                });
            }
        }
    }
}
