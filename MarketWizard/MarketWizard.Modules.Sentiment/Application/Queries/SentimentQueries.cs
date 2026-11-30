using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Sentiment.Application.Queries;

public record GetSentimentQuery : IRequest<SentimentSnapshotDto?>;

public sealed class GetSentimentHandler(ISentimentRepository repository)
    : IRequestHandler<GetSentimentQuery, SentimentSnapshotDto?>
{
    public Task<SentimentSnapshotDto?> Handle(GetSentimentQuery request, CancellationToken cancellationToken) =>
        repository.FetchLatestAsync(cancellationToken);
}