using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using MarketWizard.Contracts.Models;
using MarketWizard.Modules.Catalog.Application.Queries;
using MarketWizard.Server.Models;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class EtfThemeFundsConnectionTests
{
    [Theory]
    [InlineData(" ireland ", 2)]
    [InlineData("ACCUM", 2)]
    [InlineData("replication", 2)]
    [InlineData("fund", 2)]
    [InlineData("2", 1)]
    [InlineData("missing", 0)]
    public async Task Filters_before_cursor_paging(string search, int count)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(DispatchProxy.Create<ISender, FundSender>());
        builder.Services.AddGraphQLServer().AddQueryType<Query>().AddTypeExtension<EtfThemeFundsQuery>();
        await using var app = builder.Build();
        app.MapGraphQL();
        await app.StartAsync();
        var client = app.GetTestClient();
        const string query = "query($search: String, $after: String) { etfThemeFunds(id: \"theme\", first: 1, search: $search, after: $after) { totalCount nodes { isin } pageInfo { hasNextPage endCursor } } }";
        using var response = await client.PostAsJsonAsync("/graphql", new { query, variables = new { search } });
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(result.TryGetProperty("errors", out _), result.ToString());
        var first = result.GetProperty("data").GetProperty("etfThemeFunds");
        Assert.Equal(count, first.GetProperty("totalCount").GetInt32());
        Assert.Equal(count > 1, first.GetProperty("pageInfo").GetProperty("hasNextPage").GetBoolean());
        if (count != 2) return;
        Assert.Equal(1, first.GetProperty("nodes")[0].GetProperty("isin").GetInt64());
        var after = first.GetProperty("pageInfo").GetProperty("endCursor").GetString();
        using var nextResponse = await client.PostAsJsonAsync("/graphql", new { query, variables = new { search, after } });
        var nextResult = await nextResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(nextResult.TryGetProperty("errors", out _), nextResult.ToString());
        var next = nextResult.GetProperty("data").GetProperty("etfThemeFunds");
        Assert.Equal(2, next.GetProperty("nodes")[0].GetProperty("isin").GetInt64());
        Assert.False(next.GetProperty("pageInfo").GetProperty("hasNextPage").GetBoolean());
    }
}

public class FundSender : DispatchProxy
{
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (args?[0] is not GetEtfByIdQuery request) throw new NotSupportedException();
        EtfThemeByIdDto? detail = request.Id == "theme" ? new([
            new(2, "Second fund", 1, 1, "Accumulating", "Ireland", "Full replication"),
            new(1, "First fund", 1, 1, "Accumulating", "Ireland", "Full replication")
        ]) : null;
        return Task.FromResult(detail);
    }
}