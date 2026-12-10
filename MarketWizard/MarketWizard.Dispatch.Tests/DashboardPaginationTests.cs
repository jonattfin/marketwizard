using System.Net.Http.Json;
using System.Text.Json;
using MarketWizard.Contracts.Models;
using MarketWizard.Server.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class DashboardPaginationTests
{
    [Fact]
    public async Task Snapshot_connection_preserves_date_and_traverses_pages()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddGraphQLServer()
            .AddQueryType<DashboardTestQuery>()
            .AddTypeExtension<DashboardIndicesPagination>()
            .AddTypeExtension<DashboardNewsPagination>()
            .AddTypeExtension<DashboardSectorPagination>()
            .AddTypeExtension<DashboardGainersPagination>()
            .AddTypeExtension<DashboardLosersPagination>()
            .AddTypeExtension<DashboardTopIndustriesPagination>()
            .AddTypeExtension<DashboardWorstIndustriesPagination>();
        await using var app = builder.Build();
        app.MapGraphQL();
        await app.StartAsync();
        var client = app.GetTestClient();
        const string query = "query($after: String) { gainers { date gainersConnection(first: 1, after: $after) { nodes { country } pageInfo { hasNextPage endCursor } } } }";
        using var firstResponse = await client.PostAsJsonAsync("/graphql", new { query });
        var result = await firstResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(result.TryGetProperty("errors", out _), result.ToString());
        var snapshot = result.GetProperty("data").GetProperty("gainers");
        Assert.NotEqual(JsonValueKind.Null, snapshot.GetProperty("date").ValueKind);
        var first = snapshot.GetProperty("gainersConnection");
        Assert.Equal("US", first.GetProperty("nodes")[0].GetProperty("country").GetString());
        Assert.True(first.GetProperty("pageInfo").GetProperty("hasNextPage").GetBoolean());
        var after = first.GetProperty("pageInfo").GetProperty("endCursor").GetString();
        using var secondResponse = await client.PostAsJsonAsync("/graphql", new { query, variables = new { after } });
        result = await secondResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(result.TryGetProperty("errors", out _), result.ToString());
        var second = result.GetProperty("data").GetProperty("gainers").GetProperty("gainersConnection");
        Assert.Equal("GB", second.GetProperty("nodes")[0].GetProperty("country").GetString());
        Assert.False(second.GetProperty("pageInfo").GetProperty("hasNextPage").GetBoolean());
    }
}

public class DashboardTestQuery
{
    public GainersDataDto GetGainers(int first = 10, string? after = null)
    {
        var items = new[]
        {
            new GainersDto(SectorType.Technology, 1, "US"),
            new GainersDto(SectorType.Technology, 2, "GB")
        };
        var offset = string.IsNullOrWhiteSpace(after)
            ? 0
            : Convert.ToInt32(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(after)));
        var page = items.Skip(offset).Take(first).ToList();
        return new GainersDataDto(
            page,
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
    }
    public IndicePerformanceDataDto GetIndices() => new([]);
    public TopNewsDataDto GetNews() => new([]);
    public SectorPerformanceDataDto GetSectors() => new([]);
    public LosersDataDto GetLosers() => new([]);
    public TopIndustriesDataDto GetTopIndustries() => new([]);
    public WorstIndustriesDataDto GetWorstIndustries() => new([]);
}