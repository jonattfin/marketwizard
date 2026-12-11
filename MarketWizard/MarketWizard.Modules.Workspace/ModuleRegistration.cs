using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Initialization;
using MarketWizard.Modules.Workspace.Infrastructure.Persistence;
using MarketWizard.Modules.Workspace.Infrastructure.Repositories;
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
        builder.Services.AddScoped<IDatabaseSeeder, WorkspaceDatabaseSeeder>();
        return builder;
    }
}