namespace MarketWizard.Contracts.Models;

public record SentimentPointDto(DateTime Date, double Value, string? Rating = null);

public record SentimentIndicatorDto(
    string Key,
    string Name,
    double Value,
    string Rating,
    IReadOnlyList<SentimentPointDto> History);

public record SentimentSnapshotDto(
    DateTime Date,
    double Score,
    string Rating,
    IReadOnlyList<SentimentPointDto> History,
    IReadOnlyList<SentimentIndicatorDto> Indicators);