using Coravel.Invocable;
using MarketWizard.Modules.MarketData.Application.Notifications;
using MediatR;

namespace MarketWizard.Modules.MarketData.Infrastructure.BackgroundServices;

public sealed class DailyMarketSnapshotJob(IPublisher publisher) : IInvocable, ICancellableInvocable
{
    public CancellationToken CancellationToken { get; set; }

    public Task Invoke() =>
        publisher.Publish(new DailyMarketSnapshotNotification(), CancellationToken);
}
