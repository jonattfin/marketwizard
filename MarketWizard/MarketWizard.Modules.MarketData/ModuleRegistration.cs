using Coravel;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.BackgroundServices;
using MarketWizard.Modules.MarketData.Infrastructure.BackgroundServices;
using MarketWizard.Modules.MarketData.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Modules.MarketData;

public static class MarketDataModule
{
    public static TBuilder AddMarketDataModuleServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddRedisDistributedCache("MarketWizardCache");
        builder.Services.AddScoped<CronJobRepository>();
        builder.Services.AddScoped<ICronJobRepository>(services => new CachedCronJobRepository(
            services.GetRequiredService<CronJobRepository>(),
            services.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>(),
            services.GetRequiredService<Microsoft.Extensions.Logging.ILogger<CachedCronJobRepository>>()));
        builder.Services.AddSingleton<IMapPerformanceBuilder, MapPerformanceBuilder>();
        builder.Services.AddSingleton<IMiscRepository, MiscRepository>();
        builder.Services.AddTransient<MarketSyncJob>();
        builder.Services.AddTransient<DailyMarketSnapshotJob>();
        return builder;
    }

    public static void UseMarketDataScheduler(this IServiceProvider services) =>
        services.UseScheduler(scheduler =>
        {
            scheduler.Schedule<MarketSyncJob>()
                .EverySecond()
                .PreventOverlapping(nameof(MarketSyncJob))
                .RunOnceAtStart();

            scheduler.Schedule<DailyMarketSnapshotJob>()
                .DailyAt(0, 0)
                .PreventOverlapping(nameof(DailyMarketSnapshotJob));
        });
}