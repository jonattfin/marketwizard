using System.Reflection;
using MarketWizard.Contracts.Initialization;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Modules.MarketData.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MarketWizard.Dispatch.Tests;

internal static class TestRepositoryRegistration
{
    public static void AddRepositories(IServiceCollection services)
    {
        services.RemoveAll<ICronJobRepository>();
        services.RemoveAll<IMarketSnapshotCache>();
        services.RemoveAll<CronJobRepository>();
        services.RemoveAll<IPortfolioRepository>();
        services.RemoveAll<IEtfRepository>();
        services.RemoveAll<IStockRepository>();
        services.RemoveAll<IAccountRepository>();
        services.RemoveAll<IWatchlistRepository>();
        services.RemoveAll<IPersonalPortfolioRepository>();
        services.RemoveAll<IMiscRepository>();
        services.RemoveAll<ISentimentRepository>();
        services.RemoveAll<IFearAndGreedSource>();
        services.RemoveAll<IDatabaseSeeder>();

        services.AddSingleton(DispatchProxy.Create<ICronJobRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IMarketSnapshotCache, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IPortfolioRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IEtfRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IStockRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IAccountRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IWatchlistRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IPersonalPortfolioRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IMiscRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<ISentimentRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IFearAndGreedSource, UnusedRepository>());
        services.AddSingleton<IAccountPasswordHasher, UnusedAccountPasswordHasher>();
    }
}

internal sealed class UnusedAccountPasswordHasher : IAccountPasswordHasher
{
    public string Hash(string email, string password) => throw new InvalidOperationException("Unexpected password hash.");
    public bool Verify(string email, string passwordHash, string password) => throw new InvalidOperationException("Unexpected password verification.");
}

public class UnusedRepository : DispatchProxy
{
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
        throw new InvalidOperationException($"Unexpected repository call: {targetMethod?.Name}");
}