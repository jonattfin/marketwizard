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
            .AddMutationType<Mutation>()
            .AddSubscriptionType<Subscription>()
            .AddInMemorySubscriptions();

        return services;
    }
}