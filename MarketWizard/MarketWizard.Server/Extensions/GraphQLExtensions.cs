using MarketWizard.Modules.MarketData.Application.Notifications;
using MarketWizard.Server.Models;
using MediatR;

namespace MarketWizard.Server.Extensions;

public static class GraphQLExtensions
{
    public static IServiceCollection AddGraphQLServices(this IServiceCollection services)
    {
        services.AddTransient<INotificationHandler<MarketDataUpdatedNotification>, MarketDataUpdatedHandler>();
        services.AddGraphQLServer()
            .AddQueryType<Query>()
            .AddTypeExtension<EtfThemeFundsQuery>()
            .AddTypeExtension<LazyPortfolioDetailResolvers>()
            .AddTypeExtension<WatchlistItemsTypeExtension>()
            .AddTypeExtension<PersonalPortfolioPurchasesTypeExtension>()
            .AddTypeExtension<DashboardIndicesPagination>()
            .AddTypeExtension<DashboardNewsPagination>()
            .AddTypeExtension<DashboardSectorPagination>()
            .AddTypeExtension<DashboardGainersPagination>()
            .AddTypeExtension<DashboardLosersPagination>()
            .AddTypeExtension<DashboardTopIndustriesPagination>()
            .AddTypeExtension<DashboardWorstIndustriesPagination>()
            .AddMutationType<Mutation>()
            .AddSubscriptionType<Subscription>()
            .AddInMemorySubscriptions();

        return services;
    }
}