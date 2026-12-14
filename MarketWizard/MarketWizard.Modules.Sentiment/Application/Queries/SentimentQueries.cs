using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MarketWizard.Modules.Sentiment.Application.Queries;

public record GetSentimentQuery : IRequest<SentimentSnapshotDto?>;

public sealed class GetSentimentHandler(MarketWizardContext db)
    : IRequestHandler<GetSentimentQuery, SentimentSnapshotDto?>
{
    public async Task<SentimentSnapshotDto?> Handle(GetSentimentQuery request, CancellationToken cancellationToken)
    {
        var data = await db.FearAndGreedSnapshots.AsNoTracking()
            .OrderByDescending(x => x.Date).Select(x => x.Data).FirstOrDefaultAsync(cancellationToken);
        return data is null ? null : JsonSerializer.Deserialize<SentimentSnapshotDto>(data);
    }
}