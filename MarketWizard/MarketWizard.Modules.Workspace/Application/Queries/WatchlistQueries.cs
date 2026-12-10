using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Workspace.Application.Queries;

public record GetWatchlistsQuery(Guid UserId) : IRequest<IReadOnlyList<WatchListDto>>;
public record GetWatchlistQuery(Guid UserId, Guid Id) : IRequest<WatchListDto?>;

public class GetWatchlistsHandler(IWatchlistRepository repository) : IRequestHandler<GetWatchlistsQuery, IReadOnlyList<WatchListDto>>
{
    public Task<IReadOnlyList<WatchListDto>> Handle(GetWatchlistsQuery request, CancellationToken cancellationToken) =>
        repository.FetchWatchlists(request.UserId, cancellationToken);
}

public class GetWatchlistHandler(IWatchlistRepository repository) : IRequestHandler<GetWatchlistQuery, WatchListDto?>
{
    public Task<WatchListDto?> Handle(GetWatchlistQuery request, CancellationToken cancellationToken) =>
        repository.FetchWatchlist(request.UserId, request.Id, cancellationToken);
}