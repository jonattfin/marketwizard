using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Modules.Workspace;

public static class WorkspaceModule
{
    public static TBuilder AddWorkspaceModuleServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddScoped<IAccountRepository, AccountRepository>();
        builder.Services.AddScoped<IWatchlistRepository, WatchlistRepository>();
        builder.Services.AddScoped<IPersonalPortfolioRepository, PersonalPortfolioRepository>();
        return builder;
    }
}