using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MarketWizard.Application.Behaviors;
using MarketWizard.Modules.Catalog;
using MarketWizard.Modules.MarketData;
using MarketWizard.Modules.Sentiment;
using MarketWizard.Modules.Workspace;

namespace MarketWizard.Application;

public static class ServiceRegistration
{
    public static TBuilder AddApplicationServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddMediatR(config => config.RegisterServicesFromAssemblies(
            typeof(MarketDataModule).Assembly,
            typeof(CatalogModule).Assembly,
            typeof(WorkspaceModule).Assembly,
            typeof(SentimentModule).Assembly)
            .AddOpenBehavior(typeof(ValidationBehavior<,>)));
        builder.Services.AddValidatorsFromAssembly(typeof(WorkspaceModule).Assembly);

        builder.AddMarketDataModuleServices();
        builder.AddCatalogModuleServices();
        builder.AddWorkspaceModuleServices();
        builder.AddSentimentModuleServices();

        return builder;
    }

    public static IServiceProvider UseModuleSchedulers(this IServiceProvider services)
    {
        services.UseMarketDataScheduler();
        services.UseSentimentScheduler();
        return services;
    }
}