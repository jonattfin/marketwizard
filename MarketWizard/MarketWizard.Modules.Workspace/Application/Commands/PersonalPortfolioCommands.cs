using MarketWizard.Contracts.Exceptions;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Workspace.Application.Commands;

public record CreatePortfolioCommand(Guid UserId, string? Name) : IRequest<PersonalPortfolioDto>;
public record UpdatePortfolioCommand(Guid UserId, Guid Id, string? Name) : IRequest<PersonalPortfolioDto>;
public record DeletePortfolioCommand(Guid UserId, Guid Id) : IRequest<bool>;
public record AddEtfPurchaseCommand(
    Guid UserId,
    Guid PortfolioId,
    string? Theme,
    long Isin,
    decimal PricePerShare,
    decimal Shares) : IRequest<PortfolioEtfPurchaseDto>;
public record RemovePortfolioPurchaseCommand(Guid UserId, Guid PortfolioId, Guid PurchaseId) : IRequest<bool>;

public sealed class CreatePortfolioHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<CreatePortfolioCommand, PersonalPortfolioDto>
{
    public Task<PersonalPortfolioDto> Handle(CreatePortfolioCommand request, CancellationToken cancellationToken) =>
        repository.CreatePortfolio(request.UserId, PersonalPortfolioCommandValidation.NormalizeName(request.Name), cancellationToken);
}

public sealed class UpdatePortfolioHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<UpdatePortfolioCommand, PersonalPortfolioDto>
{
    public async Task<PersonalPortfolioDto> Handle(UpdatePortfolioCommand request, CancellationToken cancellationToken)
    {
        var name = PersonalPortfolioCommandValidation.NormalizeName(request.Name);
        return await repository.UpdatePortfolio(request.UserId, request.Id, name, cancellationToken)
               ?? throw PersonalPortfolioCommandValidation.PortfolioNotFound();
    }
}

public sealed class DeletePortfolioHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<DeletePortfolioCommand, bool>
{
    public async Task<bool> Handle(DeletePortfolioCommand request, CancellationToken cancellationToken)
    {
        if (!await repository.DeletePortfolio(request.UserId, request.Id, cancellationToken))
            throw PersonalPortfolioCommandValidation.PortfolioNotFound();
        return true;
    }
}

public sealed class AddEtfPurchaseHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<AddEtfPurchaseCommand, PortfolioEtfPurchaseDto>
{
    public async Task<PortfolioEtfPurchaseDto> Handle(AddEtfPurchaseCommand request, CancellationToken cancellationToken)
    {
        if (request.Isin <= 0 || string.IsNullOrWhiteSpace(request.Theme))
            throw new ApplicationErrorException("A valid ETF theme and ISIN are required.", "BAD_USER_INPUT");
        if (request.PricePerShare <= 0 || request.Shares <= 0 ||
            request.PricePerShare > PersonalPortfolioCommandValidation.MaximumStoredValue ||
            request.Shares > PersonalPortfolioCommandValidation.MaximumStoredValue ||
            decimal.Round(request.PricePerShare, 6) != request.PricePerShare ||
            decimal.Round(request.Shares, 6) != request.Shares)
            throw new ApplicationErrorException(
                "Price per share and number of shares must be positive and have at most 6 decimal places.",
                "BAD_USER_INPUT");

        var result = await repository.AddEtfPurchase(
            request.UserId, request.PortfolioId, request.Theme, request.Isin,
            request.PricePerShare, request.Shares, cancellationToken);
        return result.Status switch
        {
            AddPortfolioPurchaseStatus.Added => result.Purchase!,
            AddPortfolioPurchaseStatus.PortfolioNotFound => throw PersonalPortfolioCommandValidation.PortfolioNotFound(),
            AddPortfolioPurchaseStatus.EtfNotFound => throw new ApplicationErrorException(
                "The ETF was not found in this theme.", "NOT_FOUND"),
            _ => throw new InvalidOperationException($"Unsupported add-ETF-purchase status: {result.Status}.")
        };
    }
}

public sealed class RemovePortfolioPurchaseHandler(IPersonalPortfolioRepository repository)
    : IRequestHandler<RemovePortfolioPurchaseCommand, bool>
{
    public async Task<bool> Handle(RemovePortfolioPurchaseCommand request, CancellationToken cancellationToken)
    {
        if (!await repository.RemovePortfolioPurchase(
                request.UserId, request.PortfolioId, request.PurchaseId, cancellationToken))
            throw new ApplicationErrorException("The portfolio purchase was not found.", "NOT_FOUND");
        return true;
    }
}

internal static class PersonalPortfolioCommandValidation
{
    public const decimal MaximumStoredValue = 999999999999.999999m;

    public static string NormalizeName(string? name)
    {
        name = name?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            throw new ApplicationErrorException("Portfolio name must contain 1 to 100 characters.", "BAD_USER_INPUT");
        return name;
    }

    public static ApplicationErrorException PortfolioNotFound() =>
        new("The portfolio was not found.", "NOT_FOUND");
}