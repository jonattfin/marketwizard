using System.Text.Json;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Modules.Sentiment.Infrastructure.Repositories;

public sealed class FearAndGreedRepository(MarketWizardContext context) : ISentimentRepository
{
    public async Task SaveAsync(SentimentSnapshotDto snapshot, CancellationToken cancellationToken = default)
    {
        var date = DateTime.SpecifyKind(snapshot.Date.Date, DateTimeKind.Utc);
        var saved = await context.FearAndGreedSnapshots.SingleOrDefaultAsync(
            item => item.Date == date, cancellationToken);
        if (saved is null)
        {
            saved = new DailySentimentSnapshot { Date = date };
            await context.FearAndGreedSnapshots.AddAsync(saved, cancellationToken);
        }

        saved.Data = JsonSerializer.Serialize(snapshot);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<SentimentSnapshotDto?> FetchLatestAsync(CancellationToken cancellationToken = default)
    {
        var data = await context.FearAndGreedSnapshots.AsNoTracking()
            .OrderByDescending(item => item.Date)
            .Select(item => item.Data)
            .FirstOrDefaultAsync(cancellationToken);
        return data is null ? null : JsonSerializer.Deserialize<SentimentSnapshotDto>(data);
    }
}