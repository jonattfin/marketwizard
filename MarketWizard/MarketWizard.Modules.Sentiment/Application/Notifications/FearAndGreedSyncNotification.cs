using MarketWizard.Contracts.Interfaces;
using MediatR;

namespace MarketWizard.Modules.Sentiment.Application.Notifications;

public record FearAndGreedSyncNotification : INotification;

public sealed class FearAndGreedSyncNotificationHandler(
    IFearAndGreedSource source,
    ISentimentRepository repository) : INotificationHandler<FearAndGreedSyncNotification>
{
    public async Task Handle(FearAndGreedSyncNotification notification, CancellationToken cancellationToken)
    {
        var snapshot = await source.FetchAsync(cancellationToken);
        await repository.SaveAsync(snapshot, cancellationToken);
    }
}