using Coravel.Invocable;
using MarketWizard.Modules.Sentiment.Application.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MarketWizard.Modules.Sentiment.Infrastructure.BackgroundServices;

public sealed class DailyFearAndGreedJob(IPublisher publisher, ILogger<DailyFearAndGreedJob> logger)
    : IInvocable, ICancellableInvocable
{
    public CancellationToken CancellationToken { get; set; }

    public async Task Invoke()
    {
        try
        {
            await publisher.Publish(new FearAndGreedSyncNotification(), CancellationToken);
            logger.LogInformation("Saved daily Fear & Greed snapshot");
        }
        catch (OperationCanceledException) when (CancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to refresh the daily Fear & Greed snapshot");
        }
    }
}