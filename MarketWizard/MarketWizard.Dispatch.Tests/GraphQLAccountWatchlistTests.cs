using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MarketWizard.Application;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Infrastructure.Repositories;
using MarketWizard.Server.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class GraphQLAccountWatchlistTests
{
    [Fact]
    public async Task GraphQL_session_is_available_anonymously_and_rest_routes_are_absent()
    {
        await using var fixture = await Fixture.CreateAsync();
        using var client = fixture.App.GetTestClient();

        var session = await ExecuteAsync(client, "{ session { authenticated email } }");
        Assert.False(session.GetProperty("data").GetProperty("session").GetProperty("authenticated").GetBoolean());

        var watchlists = await ExecuteAsync(client, "{ watchlists { id } }");
        Assert.Equal("UNAUTHENTICATED", GetErrorCode(watchlists));

        using var response = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Registration_login_logout_and_duplicate_account_are_handled_by_graphql()
    {
        await using var fixture = await Fixture.CreateAsync();
        using var client = fixture.App.GetTestClient();
        using var registerResponse = await client.PostAsJsonAsync("/graphql", new
        {
            query = "mutation { register(email: \"investor@example.com\", password: \"long-secure-password\") { authenticated email } }"
        });
        var registration = await registerResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(registerResponse.IsSuccessStatusCode, registration.ToString());
        Assert.False(registration.TryGetProperty("errors", out _), registration.ToString());
        Assert.Contains("MarketWizard.Auth", registerResponse.Headers.GetValues("Set-Cookie").Single());
        AddCookie(client, registerResponse);

        var session = await ExecuteAsync(client, "{ session { authenticated email } }");
        var currentSession = session.GetProperty("data").GetProperty("session");
        Assert.True(currentSession.GetProperty("authenticated").GetBoolean());
        Assert.Equal("investor@example.com", currentSession.GetProperty("email").GetString());

        var duplicate = await ExecuteAsync(client,
            "mutation { register(email: \"INVESTOR@example.com\", password: \"long-secure-password\") { email } }");
        Assert.Equal("ACCOUNT_EXISTS", GetErrorCode(duplicate));

        var invalidRegistration = await ExecuteAsync(client,
            "mutation { register(email: \"short-password@example.com\", password: \"short\") { email } }");
        Assert.Equal("BAD_USER_INPUT", GetErrorCode(invalidRegistration));

        using var loginClient = fixture.App.GetTestClient();
        var invalidLogin = await ExecuteAsync(loginClient,
            "mutation { login(email: \"investor@example.com\", password: \"incorrect-password\") { email } }");
        Assert.Equal("UNAUTHENTICATED", GetErrorCode(invalidLogin));

        using var validLoginResponse = await loginClient.PostAsJsonAsync("/graphql", new
        {
            query = "mutation { login(email: \"INVESTOR@example.com\", password: \"long-secure-password\") { authenticated email } }"
        });
        var login = await validLoginResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(login.TryGetProperty("errors", out _), login.ToString());
        Assert.Contains("MarketWizard.Auth", validLoginResponse.Headers.GetValues("Set-Cookie").Single());

        var logout = await ExecuteAsync(client, "mutation { logout }");
        Assert.True(logout.GetProperty("data").GetProperty("logout").GetBoolean());
    }

    [Fact]
    public async Task Watchlists_are_isolated_and_etfs_are_validated_by_theme_and_isin()
    {
        await using var fixture = await Fixture.CreateAsync();
        using var owner = await RegisterAsync(fixture, "owner@example.com");
        using var otherUser = await RegisterAsync(fixture, "other@example.com");

        var created = await ExecuteAsync(owner, "mutation { createWatchlist(name: \"Defense ideas\") { id name } }");
        var watchlist = created.GetProperty("data").GetProperty("createWatchlist");
        var watchlistId = watchlist.GetProperty("id").GetString()!;
        await ExecuteAsync(owner, "mutation { createWatchlist(name: \"Long-term\") { id } }");

        var otherLists = await ExecuteAsync(otherUser, "{ watchlists { id } }");
        Assert.Empty(otherLists.GetProperty("data").GetProperty("watchlists").EnumerateArray());
        var otherList = await ExecuteAsync(otherUser, $"{{ watchlist(id: \"{watchlistId}\") {{ id }} }}");
        Assert.Equal(JsonValueKind.Null, otherList.GetProperty("data").GetProperty("watchlist").ValueKind);
        var missingList = await ExecuteAsync(owner,
            "{ watchlist(id: \"00000000-0000-0000-0000-000000000001\") { id } }");
        Assert.Equal(JsonValueKind.Null, missingList.GetProperty("data").GetProperty("watchlist").ValueKind);

        var forbiddenAdd = await ExecuteAsync(otherUser,
            $"mutation {{ addEtfToWatchlist(watchlistId: \"{watchlistId}\", theme: \"Defense-ETFs\", isin: 1) {{ id }} }}");
        Assert.Equal("NOT_FOUND", GetErrorCode(forbiddenAdd));
        var forbiddenRename = await ExecuteAsync(otherUser,
            $"mutation {{ updateWatchlist(id: \"{watchlistId}\", name: \"Stolen\") {{ id }} }}");
        Assert.Equal("NOT_FOUND", GetErrorCode(forbiddenRename));

        var firstEtf = await ExecuteAsync(owner,
            $"mutation {{ addEtfToWatchlist(watchlistId: \"{watchlistId}\", theme: \"Defense-ETFs\", isin: 1) {{ id name }} }}");
        var firstItem = firstEtf.GetProperty("data").GetProperty("addEtfToWatchlist");
        Assert.Equal("Defense fund", firstItem.GetProperty("name").GetString());
        var firstItemId = firstItem.GetProperty("id").GetString()!;

        var duplicateEtf = await ExecuteAsync(owner,
            $"mutation {{ addEtfToWatchlist(watchlistId: \"{watchlistId}\", theme: \"Defense-ETFs\", isin: 1) {{ id }} }}");
        Assert.Equal("ALREADY_EXISTS", GetErrorCode(duplicateEtf));

        var sameIsinOtherTheme = await ExecuteAsync(owner,
            $"mutation {{ addEtfToWatchlist(watchlistId: \"{watchlistId}\", theme: \"AI-ETFs\", isin: 1) {{ name }} }}");
        Assert.Equal("AI fund", sameIsinOtherTheme.GetProperty("data").GetProperty("addEtfToWatchlist").GetProperty("name").GetString());

        var invalidEtf = await ExecuteAsync(owner,
            $"mutation {{ addEtfToWatchlist(watchlistId: \"{watchlistId}\", theme: \"Unknown-theme\", isin: 1) {{ id }} }}");
        Assert.Equal("NOT_FOUND", GetErrorCode(invalidEtf));
        var missingIsin = await ExecuteAsync(owner,
            $"mutation {{ addEtfToWatchlist(watchlistId: \"{watchlistId}\", theme: \"Defense-ETFs\", isin: 999) {{ id }} }}");
        Assert.Equal("NOT_FOUND", GetErrorCode(missingIsin));

        var ownerLists = await ExecuteAsync(owner,
            "{ watchlists { id name items { id isin name themeId ticker } } }");
        var listResults = ownerLists.GetProperty("data").GetProperty("watchlists");
        Assert.Equal("Defense ideas", listResults[0].GetProperty("name").GetString());
        Assert.Equal("Long-term", listResults[1].GetProperty("name").GetString());
        var savedItems = listResults[0].GetProperty("items");
        Assert.Equal(2, savedItems.GetArrayLength());
        Assert.Equal(1, savedItems[0].GetProperty("isin").GetInt64());
        Assert.Equal("Defense fund", savedItems[0].GetProperty("name").GetString());
        Assert.Equal(1, savedItems[0].GetProperty("themeId").GetInt32());
        Assert.Equal("1", savedItems[0].GetProperty("ticker").GetString());
        Assert.Equal("AI fund", savedItems[1].GetProperty("name").GetString());

        var detail = await ExecuteAsync(owner,
            $"{{ watchlist(id: \"{watchlistId}\") {{ id name items {{ id isin name themeId ticker }} }} }}");
        var detailList = detail.GetProperty("data").GetProperty("watchlist");
        Assert.Equal(listResults[0].GetProperty("id").GetString(), detailList.GetProperty("id").GetString());
        Assert.Equal(savedItems[1].GetProperty("name").GetString(),
            detailList.GetProperty("items")[1].GetProperty("name").GetString());

        var renamed = await ExecuteAsync(owner,
            $"mutation {{ updateWatchlist(id: \"{watchlistId}\", name: \"Updated\") {{ name items {{ id }} }} }}");
        Assert.Equal("Updated", renamed.GetProperty("data").GetProperty("updateWatchlist").GetProperty("name").GetString());
        Assert.Equal(2, renamed.GetProperty("data").GetProperty("updateWatchlist").GetProperty("items").GetArrayLength());

        var forbiddenDeleteItem = await ExecuteAsync(otherUser,
            $"mutation {{ removeWatchlistItem(watchlistId: \"{watchlistId}\", itemId: \"{firstItemId}\") }}");
        Assert.Equal("NOT_FOUND", GetErrorCode(forbiddenDeleteItem));
        var forbiddenDeleteList = await ExecuteAsync(otherUser,
            $"mutation {{ deleteWatchlist(id: \"{watchlistId}\") }}");
        Assert.Equal("NOT_FOUND", GetErrorCode(forbiddenDeleteList));

        var deleteItem = await ExecuteAsync(owner,
            $"mutation {{ removeWatchlistItem(watchlistId: \"{watchlistId}\", itemId: \"{firstItemId}\") }}");
        Assert.True(deleteItem.GetProperty("data").GetProperty("removeWatchlistItem").GetBoolean());
        var deleteList = await ExecuteAsync(owner,
            $"mutation {{ deleteWatchlist(id: \"{watchlistId}\") }}");
        Assert.True(deleteList.GetProperty("data").GetProperty("deleteWatchlist").GetBoolean());
    }

    private static async Task<HttpClient> RegisterAsync(Fixture fixture, string email)
    {
        var client = fixture.App.GetTestClient();
        using var response = await client.PostAsJsonAsync("/graphql", new
        {
            query = $"mutation {{ register(email: \"{email}\", password: \"long-secure-password\") {{ authenticated }} }}"
        });
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(result.TryGetProperty("errors", out _), result.ToString());
        AddCookie(client, response);
        return client;
    }

    private static void AddCookie(HttpClient client, HttpResponseMessage response)
    {
        var cookie = response.Headers.GetValues("Set-Cookie").Single().Split(';', 2)[0];
        client.DefaultRequestHeaders.Add("Cookie", cookie);
    }

    private static async Task<JsonElement> ExecuteAsync(HttpClient client, string query)
    {
        using var response = await client.PostAsJsonAsync("/graphql", new { query });
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static string? GetErrorCode(JsonElement result) =>
        result.GetProperty("errors")[0].GetProperty("extensions").GetProperty("code").GetString();

    private sealed class Fixture(WebApplication app, SqliteConnection connection) : IAsyncDisposable
    {
        public WebApplication App { get; } = app;

        public static async Task<Fixture> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<MarketWizardContext>()
                .UseSqlite(connection)
                .Options;
            await using (var db = new MarketWizardContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                db.EtfThemes.AddRange(
                    new EtfTheme { Id = 1, Name = "Defense ETFs", Theme = "Defense-ETFs" },
                    new EtfTheme { Id = 2, Name = "AI ETFs", Theme = "AI-ETFs" });
                db.EtfFunds.AddRange(
                    new EtfFund
                    {
                        EtfThemeId = 1,
                        Isin = 1,
                        Name = "Defense fund",
                        UseOfProfits = "Accumulating",
                        FundDomicile = "Ireland",
                        ReplicationMethod = "Full replication"
                    },
                    new EtfFund
                    {
                        EtfThemeId = 2,
                        Isin = 1,
                        Name = "AI fund",
                        UseOfProfits = "Accumulating",
                        FundDomicile = "Ireland",
                        ReplicationMethod = "Full replication"
                    });
                await db.SaveChangesAsync();
            }

            var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Development });
            builder.WebHost.UseTestServer();
            builder.AddApplicationServices();
            TestRepositoryRegistration.AddRepositories(builder.Services);
            builder.Services.AddDbContext<MarketWizardContext>(dbOptions => dbOptions.UseSqlite(connection));
            builder.Services.AddScoped<IAccountRepository, AccountRepository>();
            builder.Services.AddScoped<IWatchlistRepository, WatchlistRepository>();
            builder.Services.AddAccountAuthentication(builder.Environment);
            builder.Services.AddGraphQLServices();

            var app = builder.Build();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapGraphQL();
            await app.StartAsync();
            return new Fixture(app, connection);
        }

        public async ValueTask DisposeAsync()
        {
            await App.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}