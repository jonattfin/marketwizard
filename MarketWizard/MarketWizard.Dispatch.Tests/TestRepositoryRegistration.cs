using System.Reflection;
using MarketWizard.Contracts.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MarketWizard.Dispatch.Tests;

internal static class TestRepositoryRegistration
{
    public static void AddRepositories(IServiceCollection services)
    {
        services.AddSingleton(DispatchProxy.Create<ICronJobRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IPortfolioRepository, UnusedRepository>());
        services.AddSingleton(DispatchProxy.Create<IEtfRepository, UnusedRepository>());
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