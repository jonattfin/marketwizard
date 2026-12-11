using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Catalog.Infrastructure.Repositories;

public sealed class StockRepository(MarketWizardContext db) : IStockRepository
{
    public async Task<StockDtoItems> FetchStocks(
        int pageNumber,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var safePageNumber = Math.Max(1, pageNumber);
        var safePageSize = Math.Max(1, pageSize);
        var offset = (int)Math.Min(((long)safePageNumber - 1) * safePageSize, int.MaxValue);
        var term = search?.Trim();
        var query = db.Stocks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
            query = query.Where(stock =>
                stock.Symbol.Contains(term) ||
                stock.Name.Contains(term) ||
                stock.Sector.Contains(term));

        var count = await query.CountAsync(cancellationToken);
        var stocks = await query
            .OrderBy(stock => stock.Symbol)
            .Skip(offset)
            .Take(safePageSize)
            .Select(stock => new StockDto(
                stock.Symbol, stock.Name, stock.Exchange, stock.Sector,
                stock.Industry, stock.Currency, stock.Description, stock.ImageUrl))
            .ToArrayAsync(cancellationToken);
        return new StockDtoItems(count, stocks);
    }

    public async Task<StockDto?> FetchStock(string symbol, CancellationToken cancellationToken = default) =>
        await db.Stocks.AsNoTracking()
            .Where(stock => stock.Symbol == symbol.ToUpperInvariant())
            .Select(stock => new StockDto(
                stock.Symbol, stock.Name, stock.Exchange, stock.Sector,
                stock.Industry, stock.Currency, stock.Description, stock.ImageUrl))
            .SingleOrDefaultAsync(cancellationToken);
}
