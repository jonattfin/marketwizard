using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MarketWizard.Modules.Sentiment.Application.Notifications;

public record FearAndGreedSyncNotification : INotification;

public sealed class FearAndGreedSyncNotificationHandler(
    IFearAndGreedSource source,
    MarketWizardContext db) : INotificationHandler<FearAndGreedSyncNotification>
{
    public async Task Handle(FearAndGreedSyncNotification notification, CancellationToken cancellationToken)
    {
        var snapshot = await source.FetchAsync(cancellationToken);
        var date = DateTime.SpecifyKind(snapshot.Date.Date, DateTimeKind.Utc);
        var saved = await db.FearAndGreedSnapshots.SingleOrDefaultAsync(x => x.Date == date, cancellationToken);
        if (saved is null)
        {
            saved = new DailySentimentSnapshot { Date = date };
            db.FearAndGreedSnapshots.Add(saved);
        }
        saved.Data = JsonSerializer.Serialize(snapshot);
        await db.SaveChangesAsync(cancellationToken);
    }
}