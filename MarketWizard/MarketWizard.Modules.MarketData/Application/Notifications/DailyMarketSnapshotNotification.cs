using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MarketWizard.Modules.MarketData.Application.Notifications;

public class DailyMarketSnapshotNotificationHandler(
    MarketWizardContext db,
    IMarketSnapshotCache snapshotCache)
    : INotificationHandler<DailyMarketSnapshotNotification>
{
    public async Task Handle(DailyMarketSnapshotNotification notification, CancellationToken cancellationToken)
    {
        var snapshot = await snapshotCache.GetAsync(cancellationToken);
        if (snapshot is null) return;
        var date = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);
        var nextDate = date.AddDays(1);
        var rows = await db.CronJobs.Where(x => x.Date >= date && x.Date < nextDate).ToListAsync(cancellationToken);
        var saved = rows.OrderBy(x => x.Date).FirstOrDefault();
        if (saved is null)
        {
            saved = new CronJob { Id = Guid.NewGuid(), Date = date };
            db.CronJobs.Add(saved);
        }
        else
        {
            db.CronJobs.RemoveRange(rows.Where(x => x.Id != saved.Id));
            saved.Date = date;
        }
        saved.TopNews = JsonSerializer.Serialize(snapshot.TopNews);
        saved.IndexPerformance = JsonSerializer.Serialize(snapshot.IndicesPerformance);
        saved.SectorPerformance = JsonSerializer.Serialize(snapshot.SectorPerformance);
        saved.MapPerformance = JsonSerializer.Serialize(snapshot.MapPerformance);
        saved.TopIndustries = JsonSerializer.Serialize(snapshot.TopIndustries);
        saved.WorstIndustries = JsonSerializer.Serialize(snapshot.WorstIndustries);
        saved.Gainers = JsonSerializer.Serialize(snapshot.Gainers);
        saved.Losers = JsonSerializer.Serialize(snapshot.Losers);
        await db.SaveChangesAsync(cancellationToken);
    }
}
