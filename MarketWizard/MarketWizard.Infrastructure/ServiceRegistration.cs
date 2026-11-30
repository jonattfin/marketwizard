using Coravel;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.BackgroundServices;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Repositories;
using MarketWizard.Infrastructure.Sentiment;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Infrastructure;

public static class ServiceRegistration
{
    public static void UseMarketSyncScheduler(this IServiceProvider services) =>
        services.UseScheduler(scheduler =>
        {
            scheduler.Schedule<MarketSyncJob>()
                .EveryFiveMinutes()
                .PreventOverlapping(nameof(MarketSyncJob))
                .RunOnceAtStart();
            scheduler.Schedule<DailyFearAndGreedJob>()
                .DailyAt(3, 0)
                .PreventOverlapping(nameof(DailyFearAndGreedJob))
                .RunOnceAtStart();
        });

    public static TBuilder AddInfrastructureServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddNpgsqlDbContext<MarketWizardContext>("MarketWizard");
        builder.AddRedisDistributedCache("MarketWizardCache");
        builder.Services.AddScoped<CronJobRepository>();
        builder.Services.AddScoped<ICronJobRepository>(services => new CachedCronJobRepository(
            services.GetRequiredService<CronJobRepository>(),
            services.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>(),
            services.GetRequiredService<Microsoft.Extensions.Logging.ILogger<CachedCronJobRepository>>()));
        
        builder.Services.AddSingleton<IMapPerformanceBuilder, MapPerformanceBuilder>();
        builder.Services.AddSingleton<IMiscRepository, MiscRepository>();
        builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        builder.Services.AddScoped<IEtfRepository, EtfRepository>();
        builder.Services.AddScoped<IAccountRepository, AccountRepository>();
        builder.Services.AddScoped<IWatchlistRepository, WatchlistRepository>();
        builder.Services.AddScoped<IPersonalPortfolioRepository, PersonalPortfolioRepository>();
        builder.Services.AddScoped<ISentimentRepository, FearAndGreedRepository>();
        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddTransient<IFearAndGreedSource, CnnFearAndGreedSource>();

        builder.Services.AddHostedService<DatabaseInitializationService>();
        builder.Services.AddTransient<MarketSyncJob>();
        builder.Services.AddTransient<DailyFearAndGreedJob>();
        builder.Services.AddScheduler();
        
        return builder;
    }
}