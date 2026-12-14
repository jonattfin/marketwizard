using MarketWizard.Contracts.Initialization;
using MarketWizard.Modules.Catalog.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Modules.Catalog;

public static class CatalogModule
{
    public static TBuilder AddCatalogModuleServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddScoped<IDatabaseSeeder, CatalogDatabaseSeeder>();
        return builder;
    }
}