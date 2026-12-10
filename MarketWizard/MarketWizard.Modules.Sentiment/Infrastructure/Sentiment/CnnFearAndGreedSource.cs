using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;

namespace MarketWizard.Modules.Sentiment.Infrastructure.Sentiment;

public sealed class CnnFearAndGreedSource(HttpClient httpClient) : IFearAndGreedSource
{
    private static readonly IndicatorDefinition[] Indicators =
    [
        new("market_momentum_sp500", "Market momentum"),
        new("stock_price_strength", "Stock price strength"),
        new("stock_price_breadth", "Stock price breadth"),
        new("put_call_options", "Put and call options"),
        new("junk_bond_demand", "Junk bond demand"),
        new("market_volatility_vix", "Market volatility", "market_volatility"),
        new("safe_haven_demand", "Safe haven demand"),
    ];

    public static IReadOnlyList<string> IndicatorKeys => Indicators.Select(indicator => indicator.Key).ToArray();

    public async Task<SentimentSnapshotDto> FetchAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,
            "https://production.dataviz.cnn.io/index/fearandgreed/graphdata/2011-01-01");
        request.Headers.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        request.Headers.Referrer = new Uri("https://www.cnn.com/markets/fear-and-greed");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.AcceptLanguage.ParseAdd("en-US,en;q=0.9");
        request.Headers.TryAddWithoutValidation("Origin", "https://www.cnn.com");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        return Parse(document.RootElement);
    }

    private static SentimentSnapshotDto Parse(JsonElement root)
    {
        var current = RequiredObject(root, "fear_and_greed");
        var history = ReadHistory(RequiredObject(root, "fear_and_greed_historical"));
        if (history.Count == 0)
            throw new InvalidDataException("CNN did not provide Fear & Greed historical data.");

        var score = ReadNumber(current, "score");
        var rating = ReadString(current, "rating");
        if (score is < 0 or > 100 || string.IsNullOrWhiteSpace(rating))
            throw new InvalidDataException("CNN provided an invalid Fear & Greed reading.");
        var date = TryReadDate(current, "timestamp") ?? history[^1].Date;
        var indicatorData = new List<SentimentIndicatorDto>(Indicators.Length);
        foreach (var definition in Indicators)
        {
            var sourceKey = new[] { definition.Key }.Concat(definition.Aliases)
                .FirstOrDefault(key => root.TryGetProperty(key, out _));
            if (sourceKey is null)
                throw new InvalidDataException($"CNN did not provide the {definition.Name} indicator.");

            var source = RequiredObject(root, sourceKey);
            var indicatorHistory = ReadHistory(source, preferScore: false);
            var value = indicatorHistory.LastOrDefault()?.Value ?? TryReadNumber(source, "score");
            var indicatorRating = TryReadString(source, "rating") ?? indicatorHistory.LastOrDefault()?.Rating;
            if (value is null || string.IsNullOrWhiteSpace(indicatorRating))
                throw new InvalidDataException($"CNN did not provide a complete {definition.Name} reading.");

            indicatorData.Add(new SentimentIndicatorDto(
                definition.Key, definition.Name, value.Value, indicatorRating, indicatorHistory));
        }

        return new SentimentSnapshotDto(date, score, rating, history, indicatorData);
    }

    private static List<SentimentPointDto> ReadHistory(JsonElement section, bool preferScore = true)
    {
        if (section.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
        {
            var dataPoints = new List<SentimentPointDto>();
            foreach (var item in data.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object ||
                    !item.TryGetProperty("x", out var timestamp) ||
                    !item.TryGetProperty("y", out var value) ||
                    !TryReadDate(timestamp, out var date) ||
                    !IsNumber(value))
                    continue;

                var rating = item.TryGetProperty("rating", out var dataRatingElement) && dataRatingElement.ValueKind == JsonValueKind.String
                    ? dataRatingElement.GetString()
                    : null;
                dataPoints.Add(new SentimentPointDto(date, value.GetDouble(), rating));
            }

            return dataPoints;
        }

        if (!section.TryGetProperty("timestamp", out var timestamps) || timestamps.ValueKind != JsonValueKind.Array)
            return [];

        var values = ReadNumericSeries(section, preferScore);
        if (values is null)
            return [];

        var ratings = section.TryGetProperty("rating", out var ratingElement) && ratingElement.ValueKind == JsonValueKind.Array
            ? ratingElement.EnumerateArray().ToArray()
            : [];
        var timestampValues = timestamps.EnumerateArray().ToArray();
        var points = new List<SentimentPointDto>(Math.Min(timestampValues.Length, values.Length));
        for (var index = 0; index < Math.Min(timestampValues.Length, values.Length); index++)
        {
            if (values[index] is not { } value || !TryReadDate(timestampValues[index], out var date))
                continue;

            var rating = index < ratings.Length && ratings[index].ValueKind == JsonValueKind.String
                ? ratings[index].GetString()
                : null;
            points.Add(new SentimentPointDto(date, value, rating));
        }

        return points;
    }

    private static double?[]? ReadNumericSeries(JsonElement section, bool preferScore)
    {
        if (preferScore && section.TryGetProperty("score", out var scores) && scores.ValueKind == JsonValueKind.Array)
            return scores.EnumerateArray().Select(value => IsNumber(value) ? (double?)value.GetDouble() : null).ToArray();

        var rawValues = section.EnumerateObject()
            .Where(property => property.Name is not "timestamp" and not "rating" and not "score")
            .Select(property => property.Value)
            .FirstOrDefault(value => value.ValueKind == JsonValueKind.Array && value.EnumerateArray().Any(IsNumber));
        if (rawValues.ValueKind == JsonValueKind.Array)
            return rawValues.EnumerateArray().Select(value => IsNumber(value) ? (double?)value.GetDouble() : null).ToArray();

        if (section.TryGetProperty("score", out scores) && scores.ValueKind == JsonValueKind.Array)
            return scores.EnumerateArray().Select(value => IsNumber(value) ? (double?)value.GetDouble() : null).ToArray();

        return null;
    }

    private static bool IsNumber(JsonElement element) => element.ValueKind == JsonValueKind.Number && element.TryGetDouble(out _);

    private static JsonElement RequiredObject(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Object
            ? value
            : throw new InvalidDataException($"CNN response is missing {name}.");

    private static double ReadNumber(JsonElement parent, string name) =>
        TryReadNumber(parent, name) ?? throw new InvalidDataException($"CNN response is missing {name}.");

    private static double? TryReadNumber(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value))
            return null;
        if (IsNumber(value))
            return value.GetDouble();
        if (value.ValueKind == JsonValueKind.Array)
            return value.EnumerateArray().Reverse().FirstOrDefault(IsNumber) is { ValueKind: JsonValueKind.Number } last
                ? last.GetDouble()
                : null;
        return null;
    }

    private static string ReadString(JsonElement parent, string name) =>
        TryReadString(parent, name) ?? throw new InvalidDataException($"CNN response is missing {name}.");

    private static string? TryReadString(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value))
            return null;
        if (value.ValueKind == JsonValueKind.String)
            return value.GetString();
        if (value.ValueKind == JsonValueKind.Array)
        {
            var last = value.EnumerateArray().Reverse()
                .FirstOrDefault(item => item.ValueKind == JsonValueKind.String);
            return last.ValueKind == JsonValueKind.String ? last.GetString() : null;
        }
        return null;
    }

    private static DateTime? TryReadDate(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && TryReadDate(value, out var date) ? date : null;

    private static bool TryReadDate(JsonElement value, out DateTime date)
    {
        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var timestamp))
        {
            date = Math.Abs(timestamp) >= 100_000_000_000
                ? DateTimeOffset.FromUnixTimeMilliseconds(timestamp).UtcDateTime
                : DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime;
            return true;
        }
        if (value.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(
                value.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
        {
            date = parsed.UtcDateTime;
            return true;
        }

        date = default;
        return false;
    }

    private sealed record IndicatorDefinition(string Key, string Name, params string[] Aliases);
}