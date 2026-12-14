using MarketWizard.Contracts.Exceptions;
using MarketWizard.Contracts.Models;
using MarketWizard.Modules.Workspace.Application;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Workspace.Application.Commands;

public record CreateWatchlistCommand(Guid UserId, string? Name) : IRequest<WatchListDto>;
public record UpdateWatchlistCommand(Guid UserId, Guid Id, string? Name) : IRequest<WatchListDto>;
public record DeleteWatchlistCommand(Guid UserId, Guid Id) : IRequest<bool>;
public record AddEtfToWatchlistCommand(Guid UserId, Guid WatchlistId, string? Theme, long Isin) : IRequest<WatchlistItemDto>;
public record AddStockToWatchlistCommand(Guid UserId, Guid WatchlistId, string? Symbol) : IRequest<WatchlistItemDto>;
public record AddLazyPortfolioToWatchlistCommand(Guid UserId, Guid WatchlistId, int LazyPortfolioId) : IRequest<WatchlistItemDto>;
public record RemoveWatchlistItemCommand(Guid UserId, Guid WatchlistId, Guid ItemId) : IRequest<bool>;

public sealed class CreateWatchlistHandler(MarketWizardContext db)
    : IRequestHandler<CreateWatchlistCommand, WatchListDto>
{
    public async Task<WatchListDto> Handle(CreateWatchlistCommand request, CancellationToken cancellationToken)
    {
        var watchlist = new Watchlist { UserId = request.UserId, Name = WatchlistCommandValidation.NormalizeName(request.Name) };
        db.Watchlists.Add(watchlist);
        await db.SaveChangesAsync(cancellationToken);
        return new WatchListDto(watchlist.Id, watchlist.Name, []);
    }
}

public sealed class UpdateWatchlistHandler(MarketWizardContext db)
    : IRequestHandler<UpdateWatchlistCommand, WatchListDto>
{
    public async Task<WatchListDto> Handle(UpdateWatchlistCommand request, CancellationToken cancellationToken)
    {
        var name = WatchlistCommandValidation.NormalizeName(request.Name);
        var watchlist = await db.Watchlists.Include(x => x.Etfs).ThenInclude(x => x.EtfFund)
            .Include(x => x.Stocks).ThenInclude(x => x.Stock)
            .Include(x => x.LazyPortfolios).ThenInclude(x => x.LazyPortfolio)
            .SingleOrDefaultAsync(x => x.Id == request.Id && x.UserId == request.UserId, cancellationToken);
        if (watchlist is null) throw WatchlistCommandValidation.WatchlistNotFound();
        watchlist.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return WorkspaceMappings.ToWatchlist(watchlist);
    }
}

public sealed class DeleteWatchlistHandler(MarketWizardContext db)
    : IRequestHandler<DeleteWatchlistCommand, bool>
{
    public async Task<bool> Handle(DeleteWatchlistCommand request, CancellationToken cancellationToken)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(x => x.Id == request.Id && x.UserId == request.UserId, cancellationToken);
        if (watchlist is null)
            throw WatchlistCommandValidation.WatchlistNotFound();
        db.Watchlists.Remove(watchlist);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed class AddEtfToWatchlistHandler(MarketWizardContext db)
    : IRequestHandler<AddEtfToWatchlistCommand, WatchlistItemDto>
{
    public async Task<WatchlistItemDto> Handle(AddEtfToWatchlistCommand request, CancellationToken cancellationToken)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(x => x.Id == request.WatchlistId && x.UserId == request.UserId, cancellationToken);
        if (watchlist is null) throw WatchlistCommandValidation.WatchlistNotFound();
        var fund = await db.EtfFunds.AsNoTracking().Where(x => x.Isin == request.Isin && x.EtfTheme.Theme == request.Theme)
            .Select(x => new { x.EtfThemeId, x.Isin, x.Name }).SingleOrDefaultAsync(cancellationToken);
        if (fund is null) throw new ApplicationErrorException("The ETF was not found in this theme.", "NOT_FOUND");
        if (await db.WatchlistEtfs.AnyAsync(x => x.WatchlistId == watchlist.Id && x.EtfThemeId == fund.EtfThemeId && x.Isin == fund.Isin, cancellationToken))
            throw AlreadyExists();
        var item = new WatchlistEtf { WatchlistId = watchlist.Id, EtfThemeId = fund.EtfThemeId, Isin = fund.Isin };
        db.WatchlistEtfs.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return new WatchlistItemDto(item.Id, fund.Isin, fund.Name, fund.EtfThemeId);
    }

    private static ApplicationErrorException AlreadyExists() =>
        new("This ETF is already in the watchlist.", "ALREADY_EXISTS");
}

public sealed class AddStockToWatchlistHandler(MarketWizardContext db)
    : IRequestHandler<AddStockToWatchlistCommand, WatchlistItemDto>
{
    public async Task<WatchlistItemDto> Handle(AddStockToWatchlistCommand request, CancellationToken cancellationToken)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(x => x.Id == request.WatchlistId && x.UserId == request.UserId, cancellationToken);
        if (watchlist is null) throw WatchlistCommandValidation.WatchlistNotFound();
        var symbol = request.Symbol!.Trim().ToUpperInvariant();
        var stock = await db.Stocks.SingleOrDefaultAsync(x => x.Symbol == symbol, cancellationToken);
        if (stock is null) throw new ApplicationErrorException("The stock was not found.", "NOT_FOUND");
        if (await db.WatchlistStocks.AnyAsync(x => x.WatchlistId == watchlist.Id && x.StockSymbol == stock.Symbol, cancellationToken))
            throw new ApplicationErrorException("This stock is already in the watchlist.", "ALREADY_EXISTS");
        var item = new WatchlistStock { WatchlistId = watchlist.Id, StockSymbol = stock.Symbol };
        db.WatchlistStocks.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return new WatchlistItemDto(item.Id, 0, stock.Name, 0, WatchlistAssetType.Stock, stock.Symbol);
    }
}

public sealed class AddLazyPortfolioToWatchlistHandler(MarketWizardContext db)
    : IRequestHandler<AddLazyPortfolioToWatchlistCommand, WatchlistItemDto>
{
    public async Task<WatchlistItemDto> Handle(AddLazyPortfolioToWatchlistCommand request, CancellationToken cancellationToken)
    {
        var watchlist = await db.Watchlists.SingleOrDefaultAsync(x => x.Id == request.WatchlistId && x.UserId == request.UserId, cancellationToken);
        if (watchlist is null) throw WatchlistCommandValidation.WatchlistNotFound();
        var portfolio = await db.LazyPortfolios.SingleOrDefaultAsync(x => x.Id == request.LazyPortfolioId, cancellationToken);
        if (portfolio is null) throw new ApplicationErrorException("The lazy portfolio was not found.", "NOT_FOUND");
        if (await db.WatchlistLazyPortfolios.AnyAsync(x => x.WatchlistId == watchlist.Id && x.LazyPortfolioId == portfolio.Id, cancellationToken))
            throw new ApplicationErrorException("This lazy portfolio is already in the watchlist.", "ALREADY_EXISTS");
        var item = new WatchlistLazyPortfolio { WatchlistId = watchlist.Id, LazyPortfolioId = portfolio.Id };
        db.WatchlistLazyPortfolios.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return new WatchlistItemDto(item.Id, 0, portfolio.Name, 0, WatchlistAssetType.LazyPortfolio, LazyPortfolioId: portfolio.Id);
    }
}

public sealed class RemoveWatchlistItemHandler(MarketWizardContext db)
    : IRequestHandler<RemoveWatchlistItemCommand, bool>
{
    public async Task<bool> Handle(RemoveWatchlistItemCommand request, CancellationToken cancellationToken)
    {
        var etf = await db.WatchlistEtfs.SingleOrDefaultAsync(x => x.Id == request.ItemId && x.WatchlistId == request.WatchlistId && x.Watchlist.UserId == request.UserId, cancellationToken);
        var stock = etf is null ? await db.WatchlistStocks.SingleOrDefaultAsync(x => x.Id == request.ItemId && x.WatchlistId == request.WatchlistId && x.Watchlist.UserId == request.UserId, cancellationToken) : null;
        var portfolio = etf is null && stock is null ? await db.WatchlistLazyPortfolios.SingleOrDefaultAsync(x => x.Id == request.ItemId && x.WatchlistId == request.WatchlistId && x.Watchlist.UserId == request.UserId, cancellationToken) : null;
        if (etf is not null) db.WatchlistEtfs.Remove(etf);
        else if (stock is not null) db.WatchlistStocks.Remove(stock);
        else if (portfolio is not null) db.WatchlistLazyPortfolios.Remove(portfolio);
        else throw new ApplicationErrorException("The watchlist item was not found.", "NOT_FOUND");
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

internal static class WatchlistCommandValidation
{
    public static string NormalizeName(string? name)
        => name?.Trim() ?? string.Empty;

    public static ApplicationErrorException WatchlistNotFound() =>
        new("The watchlist was not found.", "NOT_FOUND");
}