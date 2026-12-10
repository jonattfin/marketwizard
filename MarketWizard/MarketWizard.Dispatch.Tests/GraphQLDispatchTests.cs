using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using MarketWizard.Contracts.Models;
using MarketWizard.Modules.Catalog.Application.Queries;
using MarketWizard.Modules.MarketData.Application.Queries;
using MarketWizard.Modules.Sentiment.Application.Queries;
using MarketWizard.Server.Extensions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class GraphQLDispatchTests
{
    [Fact]
    public async Task Query_forwards_arguments_and_returns_selected_fields()
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new
            {
                query = "{ topGainers(countries: [\"US\", \"GB\"], period: \"week\") { items { country change } } }"
            });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.True(response.IsSuccessStatusCode, result.ToString());
            Assert.False(result.TryGetProperty("errors", out _), result.ToString());
            var item = result.GetProperty("data").GetProperty("topGainers").GetProperty("items")[0];
            Assert.Equal("US", item.GetProperty("country").GetString());
            Assert.Equal(2.5, item.GetProperty("change").GetDouble());
            var request = Assert.IsType<GetGainersQuery>(Assert.Single(recorder.Requests));
            Assert.Equal(new[] { "US", "GB" }, request.Countries);
            Assert.Equal("week", request.Period);
        }
    }

    [Fact]
    public async Task Sentiment_query_returns_the_persisted_snapshot_shape()
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new
            {
                query = "{ sentiment { score rating history { value } indicators { name rating } } }"
            });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.True(response.IsSuccessStatusCode, result.ToString());
            Assert.False(result.TryGetProperty("errors", out _), result.ToString());
            var sentiment = result.GetProperty("data").GetProperty("sentiment");
            Assert.Equal(61.5, sentiment.GetProperty("score").GetDouble());
            Assert.Equal("greed", sentiment.GetProperty("rating").GetString());
            Assert.Equal("Market momentum", sentiment.GetProperty("indicators")[0].GetProperty("name").GetString());
            Assert.IsType<GetSentimentQuery>(Assert.Single(recorder.Requests));
        }
    }

    [Fact]
    public async Task Etf_fund_query_forwards_theme_and_isin()
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new
            {
                query = "{ etfFund(theme: \"Defense-ETFs\", isin: 101) { isin name } }"
            });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.True(response.IsSuccessStatusCode, result.ToString());
            Assert.False(result.TryGetProperty("errors", out _), result.ToString());
            var request = Assert.IsType<GetEtfFundQuery>(Assert.Single(recorder.Requests));
            Assert.Equal("Defense-ETFs", request.Theme);
            Assert.Equal(101, request.Isin);
        }
    }

    [Theory]
    [InlineData("{ lazyPortfolios(pageNumber: 2, pageSize: 7) { numberOfLazyPortfolios } }", 2, 7)]
    [InlineData("{ lazyPortfolios { numberOfLazyPortfolios } }", 1, 5)]
    public async Task Lazy_portfolios_forwards_pagination_arguments(string query, int pageNumber, int pageSize)
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new { query });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.True(response.IsSuccessStatusCode, result.ToString());
            Assert.False(result.TryGetProperty("errors", out _), result.ToString());
            var request = Assert.IsType<GetLazyPortfoliosQuery>(Assert.Single(recorder.Requests));
            Assert.Equal(pageNumber, request.PageNumber);
            Assert.Equal(pageSize, request.PageSize);
        }
    }

    [Theory]
    [InlineData("{ etfPage(pageNumber: 2, pageSize: 7) { numberOfEtfThemes } }", 2, 7)]
    [InlineData("{ etfPage { numberOfEtfThemes } }", 1, 10)]
    public async Task Etf_page_forwards_pagination_arguments(string query, int pageNumber, int pageSize)
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new { query });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.True(response.IsSuccessStatusCode, result.ToString());
            Assert.False(result.TryGetProperty("errors", out _), result.ToString());
            var request = Assert.IsType<GetEtfPageQuery>(Assert.Single(recorder.Requests));
            Assert.Equal(pageNumber, request.PageNumber);
            Assert.Equal(pageSize, request.PageSize);
        }
    }

    [Fact]
    public async Task Lazy_portfolio_connection_returns_empty_connection()
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new { query = "{ lazyPortfolioConnection(first: 10) { totalCount nodes { id } pageInfo { hasNextPage } } }" });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(result.TryGetProperty("errors", out _), result.ToString());
            var connection = result.GetProperty("data").GetProperty("lazyPortfolioConnection");
            Assert.Equal(0, connection.GetProperty("totalCount").GetInt32());
            Assert.Empty(connection.GetProperty("nodes").EnumerateArray());
            Assert.False(connection.GetProperty("pageInfo").GetProperty("hasNextPage").GetBoolean());
            Assert.IsType<GetAllLazyPortfoliosQuery>(Assert.Single(recorder.Requests));
        }
    }

    [Fact]
    public async Task Etf_themes_connection_filters_and_traverses_cursors()
    {
        var (app, _) = await CreateApp();
        await using (app)
        {
            var client = app.GetTestClient();
            const string query = "query($after: String) { etfThemes(first: 1, after: $after, search: \" ETF \" ) { totalCount nodes { id } pageInfo { hasNextPage endCursor } } }";
            using var firstResponse = await client.PostAsJsonAsync("/graphql", new { query });
            var firstResult = await firstResponse.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(firstResult.TryGetProperty("errors", out _), firstResult.ToString());
            var first = firstResult.GetProperty("data").GetProperty("etfThemes");
            Assert.Equal(2, first.GetProperty("totalCount").GetInt32());
            Assert.Equal(1, first.GetProperty("nodes")[0].GetProperty("id").GetInt32());
            Assert.True(first.GetProperty("pageInfo").GetProperty("hasNextPage").GetBoolean());
            var after = first.GetProperty("pageInfo").GetProperty("endCursor").GetString();
            using var secondResponse = await client.PostAsJsonAsync("/graphql", new { query, variables = new { after } });
            var secondResult = await secondResponse.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(secondResult.TryGetProperty("errors", out _), secondResult.ToString());
            var second = secondResult.GetProperty("data").GetProperty("etfThemes");
            Assert.Equal(2, second.GetProperty("nodes")[0].GetProperty("id").GetInt32());
            Assert.False(second.GetProperty("pageInfo").GetProperty("hasNextPage").GetBoolean());
        }
    }

    [Theory]
    [InlineData("{ lazyPortfolioById(id: 37) { id } }", typeof(GetLazyPortfolioByIdQuery), 37)]
    [InlineData("{ etfById(id: \"theme-42\") { name } }", typeof(GetEtfThemeDetailQuery), "theme-42")]
    public async Task Missing_detail_returns_null_and_forwards_id(string query, Type requestType, object id)
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new { query });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(response.IsSuccessStatusCode, result.ToString());
            Assert.False(result.TryGetProperty("errors", out _), result.ToString());
            Assert.Equal(JsonValueKind.Null, result.GetProperty("data").EnumerateObject().Single().Value.ValueKind);
            var request = Assert.Single(recorder.Requests);
            Assert.Equal(requestType, request.GetType());
            Assert.Equal(id, requestType.GetProperty("Id")!.GetValue(request));
        }
    }

    [Fact]
    public async Task Missing_required_arguments_are_rejected()
    {
        var (app, recorder) = await CreateApp();
        await using (app)
        {
            using var response = await app.GetTestClient().PostAsJsonAsync("/graphql", new { query = "{ topGainers { items { country } } }" });
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(result.TryGetProperty("errors", out _), result.ToString());
            Assert.Empty(recorder.Requests);
        }
    }

    private static async Task<(WebApplication App, GraphQLRecordingMediator Recorder)> CreateApp()
    {
        var mediator = DispatchProxy.Create<ISender, GraphQLRecordingMediator>();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(mediator);
        builder.Services.AddGraphQLServices();
        var app = builder.Build();
        app.MapGraphQL();
        await app.StartAsync();
        return (app, (GraphQLRecordingMediator)mediator);
    }
}

public class GraphQLRecordingMediator : DispatchProxy
{
    public List<object> Requests { get; } = new();

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name != nameof(ISender.Send) || args is null || args[0] is null)
            throw new NotSupportedException();

        Requests.Add(args[0]!);
        var resultType = targetMethod.ReturnType.GetGenericArguments().Single();
        object? result = args[0] switch
        {
            GetGainersQuery => new GainersDataDto(new List<GainersDto> { new(SectorType.Technology, 2.5, "US") }),
            GetSentimentQuery => new SentimentSnapshotDto(
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), 61.5, "greed", [],
                [new SentimentIndicatorDto("market_momentum_sp500", "Market momentum", 42, "fear", [])]),
            GetLazyPortfoliosQuery => new LazyPortfolioDtoItems(0, []),
            GetAllLazyPortfoliosQuery => Array.Empty<LazyPortfolioDto>(),
            GetEtfsQuery => new EtfThemeDto[] { new(1, "First ETF", "first", "", ""), new(2, "Second", "second-etf", "", ""), new(3, "Other", "other", "", "") },
            GetEtfPageQuery => new EtfThemeDtoItems(0, []),
            GetEtfFundQuery => new EtfByIdItemDto(101, "First fund", 10, 0.2, "Accumulating", "Ireland", "Full replication"),
            _ => null
        };
        return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, new[] { result });
    }
}