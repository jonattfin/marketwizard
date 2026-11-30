using MarketWizard.Contracts.Exceptions;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Workspace.Application.Commands;

public record CreateWatchlistCommand(Guid UserId, string? Name) : IRequest<WatchListDto>;
public record UpdateWatchlistCommand(Guid UserId, Guid Id, string? Name) : IRequest<WatchListDto>;
public record DeleteWatchlistCommand(Guid UserId, Guid Id) : IRequest<bool>;
public record AddEtfToWatchlistCommand(Guid UserId, Guid WatchlistId, string? Theme, long Isin) : IRequest<WatchlistItemDto>;
public record RemoveWatchlistItemCommand(Guid UserId, Guid WatchlistId, Guid ItemId) : IRequest<bool>;

public sealed class CreateWatchlistHandler(IWatchlistRepository repository)
    : IRequestHandler<CreateWatchlistCommand, WatchListDto>
{
    public Task<WatchListDto> Handle(CreateWatchlistCommand request, CancellationToken cancellationToken) =>
        repository.CreateWatchlist(request.UserId, WatchlistCommandValidation.NormalizeName(request.Name), cancellationToken);
}

public sealed class UpdateWatchlistHandler(IWatchlistRepository repository)
    : IRequestHandler<UpdateWatchlistCommand, WatchListDto>
{
    public async Task<WatchListDto> Handle(UpdateWatchlistCommand request, CancellationToken cancellationToken)
    {
        var name = WatchlistCommandValidation.NormalizeName(request.Name);
        return await repository.UpdateWatchlist(request.UserId, request.Id, name, cancellationToken)
               ?? throw WatchlistCommandValidation.WatchlistNotFound();
    }
}

public sealed class DeleteWatchlistHandler(IWatchlistRepository repository)
    : IRequestHandler<DeleteWatchlistCommand, bool>
{
    public async Task<bool> Handle(DeleteWatchlistCommand request, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteWatchlist(request.UserId, request.Id, cancellationToken))
            throw WatchlistCommandValidation.WatchlistNotFound();
        return true;
    }
}

public sealed class AddEtfToWatchlistHandler(IWatchlistRepository repository)
    : IRequestHandler<AddEtfToWatchlistCommand, WatchlistItemDto>
{
    public async Task<WatchlistItemDto> Handle(AddEtfToWatchlistCommand request, CancellationToken cancellationToken)
    {
        if (!await repository.WatchlistExists(request.UserId, request.WatchlistId, cancellationToken))
            throw WatchlistCommandValidation.WatchlistNotFound();
        if (request.Isin <= 0 || string.IsNullOrWhiteSpace(request.Theme))
            throw new ApplicationErrorException("A valid ETF theme and ISIN are required.", "BAD_USER_INPUT");

        var result = await repository.AddEtfToWatchlist(
            request.UserId, request.WatchlistId, request.Theme, request.Isin, cancellationToken);
        return result.Status switch
        {
            AddWatchlistItemStatus.Added => result.Item!,
            AddWatchlistItemStatus.WatchlistNotFound => throw WatchlistCommandValidation.WatchlistNotFound(),
            AddWatchlistItemStatus.EtfNotFound => throw new ApplicationErrorException("The ETF was not found in this theme.", "NOT_FOUND"),
            AddWatchlistItemStatus.AlreadyExists => throw AlreadyExists(),
            _ => throw new InvalidOperationException($"Unsupported add-to-watchlist status: {result.Status}.")
        };
    }

    private static ApplicationErrorException AlreadyExists() =>
        new("This ETF is already in the watchlist.", "ALREADY_EXISTS");
}

public sealed class RemoveWatchlistItemHandler(IWatchlistRepository repository)
    : IRequestHandler<RemoveWatchlistItemCommand, bool>
{
    public async Task<bool> Handle(RemoveWatchlistItemCommand request, CancellationToken cancellationToken)
    {
        if (!await repository.RemoveWatchlistItem(request.UserId, request.WatchlistId, request.ItemId, cancellationToken))
            throw new ApplicationErrorException("The watchlist item was not found.", "NOT_FOUND");
        return true;
    }
}

internal static class WatchlistCommandValidation
{
    public static string NormalizeName(string? name)
    {
        name = name?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            throw new ApplicationErrorException("Watchlist name must contain 1 to 100 characters.", "BAD_USER_INPUT");
        return name;
    }

    public static ApplicationErrorException WatchlistNotFound() =>
        new("The watchlist was not found.", "NOT_FOUND");
}