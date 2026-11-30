using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace MarketWizard.Modules.Workspace.Application.Commands;

public sealed class RegisterAccountCommandValidator : AbstractValidator<RegisterAccountCommand>
{
    public RegisterAccountCommandValidator()
    {
        RuleFor(command => command.Email)
            .Must(IsValidEmail)
            .WithMessage("Enter a valid email address.");
        RuleFor(command => command.Password)
            .Must(password => !string.IsNullOrEmpty(password) && password.Length >= 12)
            .WithMessage("Password must be at least 12 characters.");
    }

    private static bool IsValidEmail(string? email)
    {
        var normalizedEmail = email?.Trim();
        return !string.IsNullOrWhiteSpace(normalizedEmail) && normalizedEmail.Length <= 254 &&
               new EmailAddressAttribute().IsValid(normalizedEmail);
    }
}

public sealed class CreateWatchlistCommandValidator : AbstractValidator<CreateWatchlistCommand>
{
    public CreateWatchlistCommandValidator() =>
        RuleFor(command => command.Name)
            .Must(WorkspaceCommandValidationRules.IsValidName)
            .WithMessage("Watchlist name must contain 1 to 100 characters.");
}

public sealed class UpdateWatchlistCommandValidator : AbstractValidator<UpdateWatchlistCommand>
{
    public UpdateWatchlistCommandValidator() =>
        RuleFor(command => command.Name)
            .Must(WorkspaceCommandValidationRules.IsValidName)
            .WithMessage("Watchlist name must contain 1 to 100 characters.");
}

public sealed class AddEtfToWatchlistCommandValidator : AbstractValidator<AddEtfToWatchlistCommand>
{
    public AddEtfToWatchlistCommandValidator() =>
        RuleFor(command => command)
            .Must(command => command.Isin > 0 && !string.IsNullOrWhiteSpace(command.Theme))
            .WithMessage("A valid ETF theme and ISIN are required.");
}

public sealed class CreatePortfolioCommandValidator : AbstractValidator<CreatePortfolioCommand>
{
    public CreatePortfolioCommandValidator() =>
        RuleFor(command => command.Name)
            .Must(WorkspaceCommandValidationRules.IsValidName)
            .WithMessage("Portfolio name must contain 1 to 100 characters.");
}

public sealed class UpdatePortfolioCommandValidator : AbstractValidator<UpdatePortfolioCommand>
{
    public UpdatePortfolioCommandValidator() =>
        RuleFor(command => command.Name)
            .Must(WorkspaceCommandValidationRules.IsValidName)
            .WithMessage("Portfolio name must contain 1 to 100 characters.");
}

public sealed class AddEtfPurchaseCommandValidator : AbstractValidator<AddEtfPurchaseCommand>
{
    public AddEtfPurchaseCommandValidator()
    {
        RuleFor(command => command)
            .Must(command => command.Isin > 0 && !string.IsNullOrWhiteSpace(command.Theme))
            .WithMessage("A valid ETF theme and ISIN are required.");
        RuleFor(command => command)
            .Must(command => IsValidStoredValue(command.PricePerShare) && IsValidStoredValue(command.Shares))
            .WithMessage("Price per share and number of shares must be positive and have at most 6 decimal places.");
    }

    private static bool IsValidStoredValue(decimal value) =>
        value > 0 && value <= PersonalPortfolioCommandValidation.MaximumStoredValue &&
        decimal.Round(value, 6) == value;
}

internal static class WorkspaceCommandValidationRules
{
    public static bool IsValidName(string? name)
    {
        var normalizedName = name?.Trim();
        return !string.IsNullOrWhiteSpace(normalizedName) && normalizedName.Length <= 100;
    }
}