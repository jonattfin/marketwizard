using MarketWizard.Contracts.Interfaces;
using MediatR;

namespace MarketWizard.Modules.MarketData.Application.Notifications;

public class DailyMarketSnapshotNotificationHandler(
    ICronJobRepository cronJobRepository,
    IMarketSnapshotCache snapshotCache)
    : INotificationHandler<DailyMarketSnapshotNotification>
{
    public async Task Handle(DailyMarketSnapshotNotification notification, CancellationToken cancellationToken)
    {
        var snapshot = await snapshotCache.GetAsync(cancellationToken);
        if (snapshot is not null)
            await cronJobRepository.SaveAsync(snapshot, cancellationToken);
    }
}
