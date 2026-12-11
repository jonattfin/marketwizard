using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IStockRepository
{
    Task<StockDtoItems> FetchStocks(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<StockDto?> FetchStock(string symbol, CancellationToken cancellationToken = default);
}
