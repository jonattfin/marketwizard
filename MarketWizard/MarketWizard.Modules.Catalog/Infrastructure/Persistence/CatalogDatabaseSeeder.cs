using MarketWizard.Contracts.Initialization;
using MarketWizard.Infrastructure.Persistence;

namespace MarketWizard.Modules.Catalog.Infrastructure.Persistence;

public sealed class CatalogDatabaseSeeder(MarketWizardContext context) : IDatabaseSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await PortfolioDatabaseInitializer.InitializeAsync(context, cancellationToken);
        await EtfDatabaseInitializer.InitializeAsync(context, cancellationToken);
        await StockDatabaseInitializer.InitializeAsync(context, cancellationToken);
    }
}