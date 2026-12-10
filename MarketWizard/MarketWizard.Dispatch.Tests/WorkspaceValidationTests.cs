using MarketWizard.Modules.Workspace.Application.Commands;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class WorkspaceValidationTests
{
    [Fact]
    public async Task Registration_validator_preserves_trimmed_email_and_password_rules()
    {
        var validator = new RegisterAccountCommandValidator();
        var valid = await validator.ValidateAsync(new RegisterAccountCommand(" investor@example.com ", "long-secure-password"));
        var maximumLengthEmail = await validator.ValidateAsync(new RegisterAccountCommand(
            $"{new string('a', 242)}@example.com", new string('p', 12)));
        var tooLongEmail = await validator.ValidateAsync(new RegisterAccountCommand(
            $"{new string('a', 243)}@example.com", new string('p', 12)));
        var invalidEmail = await validator.ValidateAsync(new RegisterAccountCommand("invalid", "long-secure-password"));
        var invalidPassword = await validator.ValidateAsync(new RegisterAccountCommand("investor@example.com", "short"));

        Assert.True(valid.IsValid);
        Assert.True(maximumLengthEmail.IsValid);
        Assert.Equal("Enter a valid email address.", Assert.Single(tooLongEmail.Errors).ErrorMessage);
        Assert.Equal("Enter a valid email address.", Assert.Single(invalidEmail.Errors).ErrorMessage);
        Assert.Equal("Password must be at least 12 characters.", Assert.Single(invalidPassword.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Watchlist_and_portfolio_name_validators_enforce_trimmed_length_boundaries()
    {
        var validWatchlistName = await new CreateWatchlistCommandValidator()
            .ValidateAsync(new CreateWatchlistCommand(Guid.NewGuid(), $" {new string('a', 100)} "));
        var invalidWatchlistName = await new UpdateWatchlistCommandValidator()
            .ValidateAsync(new UpdateWatchlistCommand(Guid.NewGuid(), Guid.NewGuid(), new string('a', 101)));
        var invalidPortfolioName = await new CreatePortfolioCommandValidator()
            .ValidateAsync(new CreatePortfolioCommand(Guid.NewGuid(), "  "));
        var validPortfolioName = await new UpdatePortfolioCommandValidator()
            .ValidateAsync(new UpdatePortfolioCommand(Guid.NewGuid(), Guid.NewGuid(), new string('p', 100)));

        Assert.True(validWatchlistName.IsValid);
        Assert.Equal("Watchlist name must contain 1 to 100 characters.",
            Assert.Single(invalidWatchlistName.Errors).ErrorMessage);
        Assert.Equal("Portfolio name must contain 1 to 100 characters.",
            Assert.Single(invalidPortfolioName.Errors).ErrorMessage);
        Assert.True(validPortfolioName.IsValid);
    }

    [Fact]
    public async Task Watchlist_etf_validator_rejects_nonpositive_isin_and_blank_theme()
    {
        var validator = new AddEtfToWatchlistCommandValidator();
        var valid = await validator.ValidateAsync(new AddEtfToWatchlistCommand(
            Guid.NewGuid(), Guid.NewGuid(), "Defense-ETFs", 1));
        var invalidIsin = await validator.ValidateAsync(new AddEtfToWatchlistCommand(
            Guid.NewGuid(), Guid.NewGuid(), "Defense-ETFs", 0));
        var invalidTheme = await validator.ValidateAsync(new AddEtfToWatchlistCommand(
            Guid.NewGuid(), Guid.NewGuid(), "  ", 1));

        Assert.True(valid.IsValid);
        Assert.Equal("A valid ETF theme and ISIN are required.", Assert.Single(invalidIsin.Errors).ErrorMessage);
        Assert.Equal("A valid ETF theme and ISIN are required.", Assert.Single(invalidTheme.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Portfolio_purchase_validator_enforces_positive_precision_and_storage_limit()
    {
        var validator = new AddEtfPurchaseCommandValidator();
        var valid = await validator.ValidateAsync(new AddEtfPurchaseCommand(
            Guid.NewGuid(), Guid.NewGuid(), "Defense-ETFs", 1, 999999999999.999999m, 1.123456m));
        var nonpositive = await validator.ValidateAsync(new AddEtfPurchaseCommand(
            Guid.NewGuid(), Guid.NewGuid(), "Defense-ETFs", 1, 0, 1));
        var excessivePrecision = await validator.ValidateAsync(new AddEtfPurchaseCommand(
            Guid.NewGuid(), Guid.NewGuid(), "Defense-ETFs", 1, 1.1234567m, 1));
        var tooLarge = await validator.ValidateAsync(new AddEtfPurchaseCommand(
            Guid.NewGuid(), Guid.NewGuid(), "Defense-ETFs", 1, 1000000000000m, 1));

        Assert.True(valid.IsValid);
        Assert.Equal(
            "Price per share and number of shares must be positive and have at most 6 decimal places.",
            Assert.Single(nonpositive.Errors).ErrorMessage);
        Assert.Equal(
            "Price per share and number of shares must be positive and have at most 6 decimal places.",
            Assert.Single(excessivePrecision.Errors).ErrorMessage);
        Assert.Equal(
            "Price per share and number of shares must be positive and have at most 6 decimal places.",
            Assert.Single(tooLarge.Errors).ErrorMessage);
    }
}