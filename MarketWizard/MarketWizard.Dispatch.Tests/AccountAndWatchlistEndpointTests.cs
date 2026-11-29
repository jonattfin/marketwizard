using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MarketWizard.Server.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class AccountAndWatchlistEndpointTests
{
    [Fact]
    public async Task Watchlist_endpoints_reject_anonymous_requests()
    {
        await using var fixture = await Fixture.CreateAsync();
        using var client = fixture.App.GetTestClient();

        using var listResponse = await client.GetAsync("/api/watchlists");
        using var createResponse = await client.PostAsJsonAsync("/api/watchlists", new { name = "My ETFs" });

        Assert.Equal(HttpStatusCode.Unauthorized, listResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, createResponse.StatusCode);
    }

    [Fact]
    public async Task Registration_login_and_duplicate_email_are_handled()
    {
        await using var fixture = await Fixture.CreateAsync();
        using var client = await RegisterAsync(fixture, "investor@example.com");

        using var sessionResponse = await client.GetAsync("/api/auth/me");
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(session.GetProperty("authenticated").GetBoolean());
        Assert.Equal("investor@example.com", session.GetProperty("email").GetString());

        using var duplicateResponse = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "INVESTOR@example.com",
            password = "long-secure-password"
        });
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);

        using var badPasswordResponse = await fixture.App.GetTestClient().PostAsJsonAsync("/api/auth/register", new
        {
            email = "short-password@example.com",
            password = "short"
        });
        Assert.Equal(HttpStatusCode.BadRequest, badPasswordResponse.StatusCode);

        using var loginClient = fixture.App.GetTestClient();
        using var loginResponse = await loginClient.PostAsJsonAsync("/api/auth/login", new
        {
            email = "INVESTOR@example.com",
            password = "long-secure-password"
        });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.Contains("MarketWizard.Auth", loginResponse.Headers.GetValues("Set-Cookie").Single());

        using var invalidLoginResponse = await loginClient.PostAsJsonAsync("/api/auth/login", new
        {
            email = "investor@example.com",
            password = "incorrect-password"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, invalidLoginResponse.StatusCode);
    }

    [Fact]
    public async Task Watchlists_are_isolated_and_etfs_are_validated_by_theme_and_isin()
    {
        await using var fixture = await Fixture.CreateAsync();
        using var owner = await RegisterAsync(fixture, "owner@example.com");
        using var otherUser = await RegisterAsync(fixture, "other@example.com");

        using var createResponse = await owner.PostAsJsonAsync("/api/watchlists", new { name = "Defense ideas" });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var watchlistId = created.GetProperty("id").GetString()!;

        using var otherListsResponse = await otherUser.GetAsync("/api/watchlists");
        var otherLists = await otherListsResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Empty(otherLists.EnumerateArray());
        using var otherListResponse = await otherUser.GetAsync($"/api/watchlists/{watchlistId}");
        Assert.Equal(HttpStatusCode.NotFound, otherListResponse.StatusCode);

        using var forbiddenAdd = await otherUser.PostAsJsonAsync($"/api/watchlists/{watchlistId}/items", new
        {
            theme = "Defense-ETFs",
            isin = 1
        });
        Assert.Equal(HttpStatusCode.NotFound, forbiddenAdd.StatusCode);

        using var forbiddenRename = await otherUser.PutAsJsonAsync($"/api/watchlists/{watchlistId}", new { name = "Stolen" });
        Assert.Equal(HttpStatusCode.NotFound, forbiddenRename.StatusCode);

        using var firstEtf = await owner.PostAsJsonAsync($"/api/watchlists/{watchlistId}/items", new
        {
            theme = "Defense-ETFs",
            isin = 1
        });
        Assert.Equal(HttpStatusCode.Created, firstEtf.StatusCode);
        var firstItem = await firstEtf.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Defense fund", firstItem.GetProperty("name").GetString());

        using var duplicateEtf = await owner.PostAsJsonAsync($"/api/watchlists/{watchlistId}/items", new
        {
            theme = "Defense-ETFs",
            isin = 1
        });
        Assert.Equal(HttpStatusCode.Conflict, duplicateEtf.StatusCode);

        using var sameIsinOtherTheme = await owner.PostAsJsonAsync($"/api/watchlists/{watchlistId}/items", new
        {
            theme = "AI-ETFs",
            isin = 1
        });
        Assert.Equal(HttpStatusCode.Created, sameIsinOtherTheme.StatusCode);

        using var invalidEtf = await owner.PostAsJsonAsync($"/api/watchlists/{watchlistId}/items", new
        {
            theme = "Unknown-theme",
            isin = 1
        });
        Assert.Equal(HttpStatusCode.NotFound, invalidEtf.StatusCode);

        using var missingIsin = await owner.PostAsJsonAsync($"/api/watchlists/{watchlistId}/items", new
        {
            theme = "Defense-ETFs",
            isin = 999
        });
        Assert.Equal(HttpStatusCode.NotFound, missingIsin.StatusCode);

        using var ownerListsResponse = await owner.GetAsync("/api/watchlists");
        var ownerLists = await ownerListsResponse.Content.ReadFromJsonAsync<JsonElement>();
        var savedItems = ownerLists[0].GetProperty("items");
        Assert.Equal(2, savedItems.GetArrayLength());
        Assert.Equal("AI fund", savedItems[1].GetProperty("name").GetString());

        using var rename = await owner.PutAsJsonAsync($"/api/watchlists/{watchlistId}", new { name = "Updated" });
        Assert.Equal(HttpStatusCode.OK, rename.StatusCode);
        var renamed = await rename.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, renamed.GetProperty("items").GetArrayLength());

        var itemId = firstItem.GetProperty("id").GetString();
        using var forbiddenDeleteItem = await otherUser.DeleteAsync($"/api/watchlists/{watchlistId}/items/{itemId}");
        Assert.Equal(HttpStatusCode.NotFound, forbiddenDeleteItem.StatusCode);
        using var forbiddenDeleteList = await otherUser.DeleteAsync($"/api/watchlists/{watchlistId}");
        Assert.Equal(HttpStatusCode.NotFound, forbiddenDeleteList.StatusCode);
    }

    private static async Task<HttpClient> RegisterAsync(Fixture fixture, string email)
    {
        var client = fixture.App.GetTestClient();
        using var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password = "long-secure-password"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var cookie = response.Headers.GetValues("Set-Cookie").Single().Split(';', 2)[0];
        client.DefaultRequestHeaders.Add("Cookie", cookie);
        return client;
    }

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

            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseTestServer();
            builder.Services.AddDbContext<MarketWizardContext>(dbOptions => dbOptions.UseSqlite(connection));
            builder.Services.AddAccountAuthentication(builder.Environment);

            var app = builder.Build();
            app.UseAuthentication();
            app.UseAuthorization();
            var api = app.MapGroup("/api");
            api.MapAccountEndpoints();
            api.MapWatchlistEndpoints();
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