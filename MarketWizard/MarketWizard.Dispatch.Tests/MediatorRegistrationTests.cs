using MarketWizard.Application;
using System.Reflection;
using MarketWizard.Application.Queries;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class MediatorRegistrationTests
{
    [Fact]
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
        Assert.Equal(new[] { "2", "3", "4", "5" }, recorder.Calls.Where(call => call.Arguments.Length == 3).Select(call => call.Arguments[1]));
        Assert.All(recorder.Calls, call => Assert.Equal(cancellation.Token, call.Arguments[^1]));
    }

    [Fact]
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
        await sender.Send(new GetEtfsQuery(), cancellation.Token);
        await sender.Send(new GetEtfPageQuery(2, 3), cancellation.Token);
        await sender.Send(new GetLazyPortfoliosQuery(4, 5), cancellation.Token);
        await sender.Send(new GetLazyPortfolioByIdQuery(6), cancellation.Token);

        Assert.Null(result);
        Assert.Equal("theme-42", etfRepository.Id);
        Assert.Equal(new[] { cancellation.Token, cancellation.Token, cancellation.Token }, etfRepository.Tokens);
        Assert.Equal(new[] { cancellation.Token, cancellation.Token }, portfolioRepository.Tokens);
        Assert.Equal((2, 3), etfRepository.Page);
        Assert.Equal((4, 5), portfolioRepository.Page);
    }

    private sealed class RecordingEtfRepository : IEtfRepository
    {
        public string? Id { get; private set; }
        public List<CancellationToken> Tokens { get; } = [];
        public (int PageNumber, int PageSize) Page { get; private set; }

        public Task<EtfThemeByIdDto?> FetchEtfById(string id, CancellationToken cancellationToken)
        {
            Id = id;
            Tokens.Add(cancellationToken);
            return Task.FromResult<EtfThemeByIdDto?>(null);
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