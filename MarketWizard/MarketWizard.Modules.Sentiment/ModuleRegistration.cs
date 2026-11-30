using Coravel;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.BackgroundServices;
using MarketWizard.Modules.Sentiment.Infrastructure.BackgroundServices;
using MarketWizard.Modules.Sentiment.Infrastructure.Repositories;
using MarketWizard.Modules.Sentiment.Infrastructure.Sentiment;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Modules.Sentiment;

public static class SentimentModule
{
    public static TBuilder AddSentimentModuleServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddScoped<ISentimentRepository, FearAndGreedRepository>();
        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddTransient<IFearAndGreedSource, CnnFearAndGreedSource>();
        builder.Services.AddTransient<DailyFearAndGreedJob>();
        return builder;
    }

    public static void UseSentimentScheduler(this IServiceProvider services) =>
        services.UseScheduler(scheduler =>
        {
            scheduler.Schedule<DailyFearAndGreedJob>()
                .DailyAt(3, 0)
                .PreventOverlapping(nameof(DailyFearAndGreedJob))
                .RunOnceAtStart();
        });
}