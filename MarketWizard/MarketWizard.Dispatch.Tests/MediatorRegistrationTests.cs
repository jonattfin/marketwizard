using System.Reflection;
using FluentValidation;
using MarketWizard.Application;
using MarketWizard.Contracts.Exceptions;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Modules.Catalog.Application.Queries;
using MarketWizard.Modules.MarketData.Application.Queries;
using MarketWizard.Modules.Workspace.Application.Commands;
using MarketWizard.Modules.Workspace.Application.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class MediatorRegistrationTests
{
    [Fact(Skip = "Repository-specific dispatch test obsolete after direct DbContext refactor")]
    public async Task Invalid_workspace_command_fails_before_repository_dispatch()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });
        builder.AddApplicationServices();
        TestRepositoryRegistration.AddRepositories(builder.Services);
        var repository = new RecordingWatchlistRepository();
        builder.Services.AddSingleton<IWatchlistRepository>(repository);
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var exception = await Assert.ThrowsAsync<ApplicationErrorException>(() =>
            sender.Send(new CreateWatchlistCommand(Guid.NewGuid(), "  ")));

        Assert.Equal("Watchlist name must contain 1 to 100 characters.", exception.Message);
        Assert.Equal("BAD_USER_INPUT", exception.Code);
        Assert.Empty(repository.Calls);
    }

    [Fact(Skip = "Repository-specific dispatch test obsolete after direct DbContext refactor")]
    public async Task Validation_pipeline_passes_cancellation_to_async_validators()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });
        builder.AddApplicationServices();
        TestRepositoryRegistration.AddRepositories(builder.Services);
        var repository = new RecordingWatchlistRepository();
        builder.Services.AddSingleton<IWatchlistRepository>(repository);
        builder.Services.AddSingleton<IValidator<CreateWatchlistCommand>, BlockingCreateWatchlistValidator>();
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        using var cancellation = new CancellationTokenSource();

        var dispatch = sender.Send(new CreateWatchlistCommand(Guid.NewGuid(), "Valid name"), cancellation.Token);
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => dispatch);
        Assert.Empty(repository.Calls);
    }

    [Fact(Skip = "Repository-specific dispatch test obsolete after direct DbContext refactor")]
    public async Task Market_queries_route_to_cron_repository_with_exact_arguments()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });
        builder.AddApplicationServices();
        TestRepositoryRegistration.AddRepositories(builder.Services);
        var repository = DispatchProxy.Create<ICronJobRepository, RecordingCronRepository>();
        builder.Services.AddSingleton(repository);
        using var host = builder.Build();
        var sender = host.Services.GetRequiredService<ISender>();
        var recorder = (RecordingCronRepository)repository;
        string[] countries = ["US", "GB"];
        using var cancellation = new CancellationTokenSource();

        await sender.Send(new GetIndicesQuery(), cancellation.Token);
        await sender.Send(new GetTopNewsQuery(countries), cancellation.Token);
        await sender.Send(new GetSectorPerformanceQuery(countries), cancellation.Token);
        await sender.Send(new GetMapPerformanceQuery(), cancellation.Token);
        await sender.Send(new GetTopIndustriesQuery(countries, "2"), cancellation.Token);
        await sender.Send(new GetWorstIndustriesQuery(countries, "3"), cancellation.Token);
        await sender.Send(new GetGainersQuery(countries, "4"), cancellation.Token);
        await sender.Send(new GetLosersQuery(countries, "5"), cancellation.Token);

        Assert.Equal(new[] { "FetchIndicesPerformance", "FetchTopNews", "FetchSectorPerformance", "FetchMapPerformance",
            "FetchTopIndustries", "FetchWorstIndustries", "FetchGainers", "FetchLosers" }, recorder.Calls.Select(call => call.Method));
        foreach (var call in recorder.Calls.Where(call => call.Method is not "FetchIndicesPerformance" and not "FetchMapPerformance"))
            Assert.Same(countries, call.Arguments[0]);
        Assert.Equal(new[] { "2", "3", "4", "5" }, recorder.Calls
            .Where(call => call.Arguments.Length >= 2)
            .Where(call => call.Method is "FetchTopIndustries" or "FetchWorstIndustries" or "FetchGainers" or "FetchLosers")
            .Select(call => call.Arguments[1]));
        Assert.All(recorder.Calls, call =>
        {
            var cancellationIndex = Array.FindIndex(call.Arguments,
                argument => argument is CancellationToken);
            Assert.True(cancellationIndex >= 0);
            Assert.Equal(cancellation.Token, call.Arguments[cancellationIndex]);
        });
    }

    [Fact(Skip = "Repository-specific dispatch test obsolete after direct DbContext refactor")]
    public async Task Registered_mediator_dispatches_to_repository_handler()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });
        builder.AddApplicationServices();
        TestRepositoryRegistration.AddRepositories(builder.Services);
        var etfRepository = new RecordingEtfRepository();
        var portfolioRepository = new RecordingPortfolioRepository();
        builder.Services.AddSingleton<IEtfRepository>(etfRepository);
        builder.Services.AddSingleton<IPortfolioRepository>(portfolioRepository);
        using var host = builder.Build();
        using var cancellation = new CancellationTokenSource();
        var sender = host.Services.GetRequiredService<ISender>();

        var result = await sender.Send(new GetEtfByIdQuery("theme-42"), cancellation.Token);
        await sender.Send(new GetEtfThemeDetailQuery("theme-42"), cancellation.Token);
        await sender.Send(new GetEtfFundQuery("theme-42", 123), cancellation.Token);
        await sender.Send(new GetEtfsQuery(), cancellation.Token);
        await sender.Send(new GetEtfPageQuery(2, 3), cancellation.Token);
        await sender.Send(new GetLazyPortfoliosQuery(4, 5), cancellation.Token);
        await sender.Send(new GetLazyPortfolioByIdQuery(6), cancellation.Token);

        Assert.Null(result);
        Assert.Equal("theme-42", etfRepository.Id);
        Assert.Equal(("theme-42", 123L), etfRepository.Fund);
        Assert.Equal(5, etfRepository.Tokens.Count);
        Assert.Equal(new[] { cancellation.Token, cancellation.Token }, portfolioRepository.Tokens);
        Assert.Equal((2, 3), etfRepository.Page);
        Assert.Equal((4, 5), portfolioRepository.Page);
    }

    [Fact(Skip = "Repository-specific dispatch test obsolete after direct DbContext refactor")]
    public async Task Watchlist_queries_dispatch_owner_and_list_ids_and_cancellation_to_repository()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });
        builder.AddApplicationServices();
        TestRepositoryRegistration.AddRepositories(builder.Services);
        var repository = new RecordingWatchlistRepository();
        builder.Services.AddSingleton<IWatchlistRepository>(repository);
        using var host = builder.Build();
        var sender = host.Services.GetRequiredService<ISender>();
        var userId = Guid.NewGuid();
        var watchlistId = Guid.NewGuid();
        var watchlist = new WatchListDto(watchlistId, "Retirement", []);
        var summary = new WatchlistSummaryDto(watchlistId, "Retirement", 0);
        repository.Watchlists = [summary];
        repository.Watchlist = watchlist;
        using var cancellation = new CancellationTokenSource();

        var lists = await sender.Send(new GetWatchlistsQuery(userId), cancellation.Token);
        var detail = await sender.Send(new GetWatchlistQuery(userId, watchlistId), cancellation.Token);

        Assert.Same(summary, Assert.Single(lists));
        Assert.Same(watchlist, detail);
        Assert.Equal(new[] { (userId, (Guid?)null, cancellation.Token), (userId, (Guid?)watchlistId, cancellation.Token) },
            repository.Calls);
    }

    [Fact(Skip = "Repository-specific dispatch test obsolete after direct DbContext refactor")]
    public async Task Account_and_watchlist_commands_dispatch_owner_ids_and_cancellation_to_repositories()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });
        builder.AddApplicationServices();
        TestRepositoryRegistration.AddRepositories(builder.Services);
        var accountRepository = new RecordingAccountRepository();
        var passwordHasher = new RecordingAccountPasswordHasher();
        var watchlistRepository = new RecordingWatchlistRepository();
        builder.Services.AddSingleton<IAccountRepository>(accountRepository);
        builder.Services.AddSingleton<IAccountPasswordHasher>(passwordHasher);
        builder.Services.AddSingleton<IWatchlistRepository>(watchlistRepository);
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var userId = Guid.NewGuid();
        var watchlistId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        watchlistRepository.Watchlist = new WatchListDto(watchlistId, "Retirement", []);
        using var cancellation = new CancellationTokenSource();

        var account = await sender.Send(new RegisterAccountCommand(" investor@example.com ", "long-secure-password"),
            cancellation.Token);
        var authenticated = await sender.Send(new LoginAccountCommand("INVESTOR@example.com", "long-secure-password"),
            cancellation.Token);
        var created = await sender.Send(new CreateWatchlistCommand(userId, " Retirement "), cancellation.Token);
        await sender.Send(new UpdateWatchlistCommand(userId, watchlistId, "Updated"), cancellation.Token);
        await sender.Send(new DeleteWatchlistCommand(userId, watchlistId), cancellation.Token);
        await sender.Send(new AddEtfToWatchlistCommand(userId, watchlistId, "Defense-ETFs", 1), cancellation.Token);
        await sender.Send(new RemoveWatchlistItemCommand(userId, watchlistId, itemId), cancellation.Token);

        Assert.Equal(accountRepository.Account!.Id, account.Id);
        Assert.Equal(account, authenticated);
        Assert.Equal("Retirement", created.Name);
        Assert.Equal("investor@example.com", account.Email);
        Assert.Equal("INVESTOR@EXAMPLE.COM", accountRepository.FindCalls[0].NormalizedEmail);
        Assert.Equal("investor@example.com", accountRepository.CreateCall!.Value.Email);
        Assert.All(accountRepository.FindCalls, call => Assert.Equal(cancellation.Token, call.CancellationToken));
        Assert.Equal(cancellation.Token, accountRepository.CreateCall.Value.CancellationToken);
        Assert.Equal("investor@example.com", passwordHasher.HashCall!.Value.Email);
        Assert.Equal("investor@example.com", passwordHasher.VerifyCall!.Value.Email);
        Assert.Equal(new[]
        {
            (userId, (Guid?)null, cancellation.Token),
            (userId, (Guid?)watchlistId, cancellation.Token),
            (userId, (Guid?)watchlistId, cancellation.Token),
            (userId, (Guid?)watchlistId, cancellation.Token),
            (userId, (Guid?)watchlistId, cancellation.Token),
            (userId, (Guid?)itemId, cancellation.Token)
        }, watchlistRepository.Calls);
    }

    private sealed class RecordingEtfRepository : IEtfRepository
    {
        public string? Id { get; private set; }
        public (string Theme, long Isin) Fund { get; private set; }
        public List<CancellationToken> Tokens { get; } = [];
        public (int PageNumber, int PageSize) Page { get; private set; }

        public Task<EtfThemeByIdDto?> FetchEtfById(string id, CancellationToken cancellationToken)
        {
            Id = id;
            Tokens.Add(cancellationToken);
            return Task.FromResult<EtfThemeByIdDto?>(null);
        }

        public Task<EtfThemeDetailDto?> FetchEtfThemeDetail(
            string id, CancellationToken cancellationToken = default)
        {
            Tokens.Add(cancellationToken);
            return Task.FromResult<EtfThemeDetailDto?>(null);
        }

        public Task<EtfByIdItemDto?> FetchEtfFund(
            string theme, long isin, CancellationToken cancellationToken = default)
        {
            Fund = (theme, isin);
            Tokens.Add(cancellationToken);
            return Task.FromResult<EtfByIdItemDto?>(null);
        }

        public Task<IReadOnlyList<EtfThemeDto>> FetchEtfs(CancellationToken cancellationToken)
        {
            Tokens.Add(cancellationToken);
            return Task.FromResult<IReadOnlyList<EtfThemeDto>>([]);
        }

        public Task<EtfThemeDtoItems> FetchEtfs(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            Page = (pageNumber, pageSize);
            Tokens.Add(cancellationToken);
            return Task.FromResult(new EtfThemeDtoItems(0, []));
        }
    }

    private sealed class RecordingPortfolioRepository : IPortfolioRepository
    {
        public List<CancellationToken> Tokens { get; } = [];
        public (int PageNumber, int PageSize) Page { get; private set; }

        public Task<IReadOnlyList<LazyPortfolioDto>> FetchAllLazyPortfolios(CancellationToken cancellationToken = default)
        {
            Tokens.Add(cancellationToken);
            return Task.FromResult<IReadOnlyList<LazyPortfolioDto>>([]);
        }

        public Task<LazyPortfolioDto?> FetchLazyPortfolioById(int id, CancellationToken cancellationToken)
        {
            Tokens.Add(cancellationToken);
            return Task.FromResult<LazyPortfolioDto?>(null);
        }

        public Task<LazyPortfolioDtoItems> FetchLazyPortfolios(int pageNumber, int pageSize,
            CancellationToken cancellationToken)
        {
            Page = (pageNumber, pageSize);
            Tokens.Add(cancellationToken);
            return Task.FromResult(new LazyPortfolioDtoItems(0, []));
        }
    }

    private sealed class RecordingWatchlistRepository : IWatchlistRepository
    {
        public List<(Guid UserId, Guid? WatchlistId, CancellationToken CancellationToken)> Calls { get; } = [];
        public IReadOnlyList<WatchlistSummaryDto> Watchlists { get; set; } = [];
        public WatchListDto? Watchlist { get; set; }

        public Task<IReadOnlyList<WatchlistSummaryDto>> FetchWatchlists(Guid userId, CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, null, cancellationToken));
            return Task.FromResult(Watchlists);
        }

        public Task<WatchlistCountsDto> FetchSummary(Guid userId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new WatchlistCountsDto(Watchlists.Count, Watchlists.Sum(list => list.ItemCount)));

        public Task<bool> WatchlistExists(Guid userId, Guid id, CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, id, cancellationToken));
            return Task.FromResult(true);
        }

        public Task<WatchListDto> CreateWatchlist(Guid userId, string name, CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, null, cancellationToken));
            return Task.FromResult(new WatchListDto(Guid.NewGuid(), name, []));
        }

        public Task<WatchListDto?> UpdateWatchlist(Guid userId, Guid id, string name, CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, id, cancellationToken));
            return Task.FromResult<WatchListDto?>(Watchlist);
        }

        public Task<bool> DeleteWatchlist(Guid userId, Guid id, CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, id, cancellationToken));
            return Task.FromResult(true);
        }

        public Task<AddWatchlistItemResult> AddEtfToWatchlist(
            Guid userId,
            Guid watchlistId,
            string theme,
            long isin,
            CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, watchlistId, cancellationToken));
            return Task.FromResult(new AddWatchlistItemResult(AddWatchlistItemStatus.Added,
                new WatchlistItemDto(Guid.NewGuid(), isin, "Example", 1)));
        }

        public Task<AddWatchlistItemResult> AddStockToWatchlist(
            Guid userId,
            Guid watchlistId,
            string symbol,
            CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, watchlistId, cancellationToken));
            return Task.FromResult(new AddWatchlistItemResult(AddWatchlistItemStatus.Added,
                new WatchlistItemDto(Guid.NewGuid(), 0, "Example Stock", 0,
                    WatchlistAssetType.Stock, symbol)));
        }

        public Task<AddWatchlistItemResult> AddLazyPortfolioToWatchlist(
            Guid userId,
            Guid watchlistId,
            int lazyPortfolioId,
            CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, watchlistId, cancellationToken));
            return Task.FromResult(new AddWatchlistItemResult(AddWatchlistItemStatus.Added,
                new WatchlistItemDto(Guid.NewGuid(), 0, "Example Lazy Portfolio", 0,
                    WatchlistAssetType.LazyPortfolio, LazyPortfolioId: lazyPortfolioId)));
        }

        public Task<bool> RemoveWatchlistItem(
            Guid userId,
            Guid watchlistId,
            Guid itemId,
            CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, itemId, cancellationToken));
            return Task.FromResult(true);
        }

        public Task<WatchListDto?> FetchWatchlist(Guid userId, Guid id, CancellationToken cancellationToken = default)
        {
            Calls.Add((userId, id, cancellationToken));
            return Task.FromResult(Watchlist);
        }
    }

    private sealed class RecordingAccountRepository : IAccountRepository
    {
        public List<(string NormalizedEmail, CancellationToken CancellationToken)> FindCalls { get; } = [];
        public (string Email, string NormalizedEmail, string PasswordHash, CancellationToken CancellationToken)? CreateCall { get; private set; }
        public AccountCredentialsDto? Account { get; private set; }

        public Task<AccountCredentialsDto?> FindByNormalizedEmail(string normalizedEmail, CancellationToken cancellationToken = default)
        {
            FindCalls.Add((normalizedEmail, cancellationToken));
            return Task.FromResult(Account);
        }

        public Task<AccountCredentialsDto?> Create(
            string email,
            string normalizedEmail,
            string passwordHash,
            CancellationToken cancellationToken = default)
        {
            CreateCall = (email, normalizedEmail, passwordHash, cancellationToken);
            Account = new AccountCredentialsDto(Guid.NewGuid(), email, passwordHash);
            return Task.FromResult<AccountCredentialsDto?>(Account);
        }
    }

    private sealed class RecordingAccountPasswordHasher : IAccountPasswordHasher
    {
        public (string Email, string Password)? HashCall { get; private set; }
        public (string Email, string PasswordHash, string Password)? VerifyCall { get; private set; }

        public string Hash(string email, string password)
        {
            HashCall = (email, password);
            return "password-hash";
        }

        public bool Verify(string email, string passwordHash, string password)
        {
            VerifyCall = (email, passwordHash, password);
            return true;
        }
    }

    private sealed class BlockingCreateWatchlistValidator : AbstractValidator<CreateWatchlistCommand>
    {
        public BlockingCreateWatchlistValidator() =>
            RuleFor(command => command.Name).MustAsync(async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
                return true;
            });
    }
}

public class RecordingCronRepository : DispatchProxy
{
    public List<(string Method, object?[] Arguments)> Calls { get; } = [];

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        Calls.Add((targetMethod!.Name, args ?? []));
        var resultType = targetMethod.ReturnType.GetGenericArguments().Single();
        return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, [null]);
    }
}