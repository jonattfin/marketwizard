using MarketWizard.Contracts.Initialization;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Modules.Catalog.Infrastructure.Persistence;
using MarketWizard.Modules.Catalog.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Modules.Catalog;

public static class CatalogModule
{
    public static TBuilder AddCatalogModuleServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        builder.Services.AddScoped<IEtfRepository, EtfRepository>();
        builder.Services.AddScoped<IStockRepository, StockRepository>();
        builder.Services.AddScoped<IDatabaseSeeder, CatalogDatabaseSeeder>();
        return builder;
    }
}