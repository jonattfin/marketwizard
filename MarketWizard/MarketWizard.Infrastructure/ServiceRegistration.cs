using Coravel;
using MarketWizard.Infrastructure.BackgroundServices;
using MarketWizard.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MarketWizard.Infrastructure;

public static class ServiceRegistration
{
    public static TBuilder AddInfrastructureServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddNpgsqlDbContext<MarketWizardContext>("MarketWizard");
        builder.Services.AddHostedService<DatabaseInitializationService>();
        builder.Services.AddScheduler();
        
        return builder;
    }
}