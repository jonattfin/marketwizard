using System.Net;
using System.Reflection;
using System.Text.Json;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.BackgroundServices;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Modules.Sentiment.Application.Notifications;
using MarketWizard.Modules.Sentiment.Infrastructure.BackgroundServices;
using MarketWizard.Modules.Sentiment.Infrastructure.Repositories;
using MarketWizard.Modules.Sentiment.Infrastructure.Sentiment;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class FearAndGreedPipelineTests
{
    [Fact]
    public async Task Source_parses_CNN_current_reading_and_historical_indicators()
    {
        using var client = new HttpClient(new JsonHandler(CnnPayload()));
        var source = new CnnFearAndGreedSource(client);

        var result = await source.FetchAsync();

        Assert.Equal(61.5, result.Score);
        Assert.Equal("greed", result.Rating);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1770000000).UtcDateTime, result.Date);
        Assert.Equal(2, result.History.Count);
        Assert.Equal(7, result.Indicators.Count);
        Assert.Equal(2.5, result.Indicators[0].History[0].Value);
        Assert.Equal(3.5, result.Indicators[0].Value);
        Assert.Equal("greed", result.Indicators[0].Rating);
        Assert.Equal("fear", result.Indicators[0].History[0].Rating);
    }

    [Fact]
    public async Task Source_rejects_incomplete_CNN_payloads()
    {
        using var client = new HttpClient(new JsonHandler("""{"fear_and_greed":{"score":40,"rating":"fear"}}"""));
        var source = new CnnFearAndGreedSource(client);

        await Assert.ThrowsAsync<InvalidDataException>(() => source.FetchAsync());
    }

    [Fact]
    public async Task Repository_upserts_daily_snapshot_and_returns_latest_complete_data()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>().UseSqlite(connection).Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var repository = new FearAndGreedRepository(db);
        var day = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        Assert.Null(await repository.FetchLatestAsync());
        await repository.SaveAsync(Snapshot(day, 40));
        await repository.SaveAsync(Snapshot(day.AddHours(12), 45));
        await repository.SaveAsync(Snapshot(day.AddDays(1), 55));

        var latest = await repository.FetchLatestAsync();

        Assert.Equal(2, await db.FearAndGreedSnapshots.CountAsync());
        Assert.Equal(55, latest!.Score);
        Assert.Equal(7, latest.Indicators.Count);
    }

    [Fact]
    public async Task Sync_handler_does_not_save_when_the_source_fails()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MarketWizardContext>().UseSqlite(connection).Options;
        await using var db = new MarketWizardContext(options);
        await db.Database.EnsureCreatedAsync();
        var handler = new FearAndGreedSyncNotificationHandler(new FailedFearAndGreedSource(), db);

        await Assert.ThrowsAsync<HttpRequestException>(() => handler.Handle(new FearAndGreedSyncNotification(), CancellationToken.None));

        Assert.Equal(0, await db.FearAndGreedSnapshots.CountAsync());
    }

    [Fact]
    public async Task Daily_job_publishes_the_sync_notification()
    {
        var publisher = DispatchProxy.Create<IPublisher, SentimentRecordingPublisher>();
        var job = new DailyFearAndGreedJob(publisher, NullLogger<DailyFearAndGreedJob>.Instance);

        await job.Invoke();

        Assert.IsType<FearAndGreedSyncNotification>(Assert.Single(((SentimentRecordingPublisher)publisher).Notifications));
    }

    private static SentimentSnapshotDto Snapshot(DateTime date, double score) => new(
        date, score, "neutral", [], Enumerable.Range(0, 7)
            .Select(index => new SentimentIndicatorDto($"indicator-{index}", $"Indicator {index}", score, "neutral", []))
            .ToArray());

    private static string CnnPayload()
    {
        var indicators = new Dictionary<string, object>();
        foreach (var key in CnnFearAndGreedSource.IndicatorKeys)
        {
            indicators[key] = new
            {
                data = new[]
                {
                    new { x = 1769913600000L, y = 2.5, rating = "fear" },
                    new { x = 1770000000000L, y = 3.5, rating = "greed" },
                },
            };
        }

        var payload = new Dictionary<string, object>
        {
            ["fear_and_greed"] = new { score = 61.5, rating = "greed", timestamp = 1770000000 },
            ["fear_and_greed_historical"] = new
            {
                data = new[]
                {
                    new { x = 1769913600000L, y = 58.0, rating = "neutral" },
                    new { x = 1770000000000L, y = 61.5, rating = "greed" },
                },
            },
        };
        foreach (var indicator in indicators)
            payload[indicator.Key] = indicator.Value;

        return JsonSerializer.Serialize(payload);
    }

    private sealed class JsonHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
    }

    private sealed class FailedFearAndGreedSource : IFearAndGreedSource
    {
        public Task<SentimentSnapshotDto> FetchAsync(CancellationToken cancellationToken = default) =>
            Task.FromException<SentimentSnapshotDto>(new HttpRequestException("Source unavailable"));
    }

    private sealed class RecordingSentimentRepository : ISentimentRepository
    {
        public int Saves { get; private set; }
        public Task SaveAsync(SentimentSnapshotDto snapshot, CancellationToken cancellationToken = default)
        {
            Saves++;
            return Task.CompletedTask;
        }

        public Task<SentimentSnapshotDto?> FetchLatestAsync(CancellationToken cancellationToken = default) => Task.FromResult<SentimentSnapshotDto?>(null);
    }
}

public class SentimentRecordingPublisher : DispatchProxy
{
    public List<object> Notifications { get; } = [];

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        Notifications.Add(args![0]!);
        return Task.CompletedTask;
    }
}