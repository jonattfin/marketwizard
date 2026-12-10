using MarketWizard.Application;
using MarketWizard.Contracts.Initialization;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Contracts.Exceptions;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Modules.Catalog;
using MarketWizard.Modules.Catalog.Application.Queries;
using MarketWizard.Modules.MarketData;
using MarketWizard.Modules.MarketData.Application.Queries;
using MarketWizard.Modules.Sentiment;
using MarketWizard.Modules.Sentiment.Application.Queries;
using MarketWizard.Modules.Workspace;
using MarketWizard.Modules.Workspace.Application.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class ModuleArchitectureTests
{
    [Fact]
    public void Feature_modules_are_separate_and_only_depend_on_shared_projects()
    {
        var modules = new[]
        {
            typeof(MarketDataModule).Assembly,
            typeof(CatalogModule).Assembly,
            typeof(WorkspaceModule).Assembly,
            typeof(SentimentModule).Assembly
        };
        var moduleNames = modules.Select(assembly => assembly.GetName().Name!).ToArray();

        Assert.Equal(4, moduleNames.Distinct().Count());
        foreach (var module in modules)
        {
            var moduleNamespace = module.GetName().Name!;
            Assert.All(module.GetExportedTypes(), type =>
                Assert.True(type.Namespace == moduleNamespace ||
                            type.Namespace?.StartsWith($"{moduleNamespace}.", StringComparison.Ordinal) == true,
                    $"{type.FullName} is outside the {moduleNamespace} namespace."));

            var dependencies = module.GetReferencedAssemblies().Select(assembly => assembly.Name!).ToArray();
            Assert.Contains(typeof(MarketWizard.Contracts.Interfaces.ICronJobRepository).Assembly.GetName().Name!, dependencies);
            Assert.Contains(typeof(MarketWizardContext).Assembly.GetName().Name!, dependencies);
            Assert.DoesNotContain(dependencies, dependency =>
                dependency.StartsWith("MarketWizard.Modules.", StringComparison.Ordinal) && dependency != module.GetName().Name);
        }

        var applicationDependencies = typeof(MarketWizard.Application.ServiceRegistration).Assembly.GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .ToArray();
        Assert.All(moduleNames, moduleName => Assert.Contains(moduleName, applicationDependencies));

        var infrastructureDependencies = typeof(MarketWizardContext).Assembly.GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .ToArray();
        Assert.DoesNotContain("MarketWizard.Application", infrastructureDependencies);
        Assert.DoesNotContain(infrastructureDependencies, dependency =>
            dependency?.StartsWith("MarketWizard.Modules.", StringComparison.Ordinal) == true);

        Assert.Equal("MarketWizard.Contracts.Exceptions", typeof(ApplicationErrorException).Namespace);
    }

    [Fact]
    public void Application_composition_registers_handlers_and_services_for_each_module()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });
        builder.AddApplicationServices();

        var handlerServices = builder.Services
            .Where(descriptor => descriptor.ServiceType.IsGenericType &&
                                 descriptor.ServiceType.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
            .Select(descriptor => descriptor.ServiceType)
            .ToArray();
        Assert.Contains(typeof(IRequestHandler<GetIndicesQuery, IndicePerformanceDataDto>), handlerServices);
        Assert.Contains(typeof(IRequestHandler<GetEtfsQuery, IReadOnlyList<EtfThemeDto>>), handlerServices);
        Assert.Contains(typeof(IRequestHandler<GetWatchlistsQuery, IReadOnlyList<WatchlistSummaryDto>>), handlerServices);
        Assert.Contains(typeof(IRequestHandler<GetSentimentQuery, SentimentSnapshotDto?>), handlerServices);

        var serviceTypes = builder.Services.Select(descriptor => descriptor.ServiceType).ToArray();
        Assert.Contains(typeof(ICronJobRepository), serviceTypes);
        Assert.Contains(typeof(IEtfRepository), serviceTypes);
        Assert.Contains(typeof(IPortfolioRepository), serviceTypes);
        Assert.Contains(typeof(IAccountRepository), serviceTypes);
        Assert.Contains(typeof(IWatchlistRepository), serviceTypes);
        Assert.Contains(typeof(IPersonalPortfolioRepository), serviceTypes);
        Assert.Contains(typeof(ISentimentRepository), serviceTypes);
        Assert.Contains(typeof(IFearAndGreedSource), serviceTypes);
        Assert.Contains(typeof(IDatabaseSeeder), serviceTypes);
    }
}