using MarketWizard.Contracts.Initialization;
using MarketWizard.Modules.Workspace.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Modules.Workspace;

public static class WorkspaceModule
{
    public static TBuilder AddWorkspaceModuleServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddScoped<IDatabaseSeeder, WorkspaceDatabaseSeeder>();
        return builder;
    }
}