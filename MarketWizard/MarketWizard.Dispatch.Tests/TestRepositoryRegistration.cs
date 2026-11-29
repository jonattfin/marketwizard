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
        services.AddSingleton(DispatchProxy.Create<IMiscRepository, UnusedRepository>());
    }
}

public class UnusedRepository : DispatchProxy
{
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
        throw new InvalidOperationException($"Unexpected repository call: {targetMethod?.Name}");
}