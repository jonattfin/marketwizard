using System.ComponentModel.DataAnnotations;
using MarketWizard.Contracts.Exceptions;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MediatR;

namespace MarketWizard.Modules.Workspace.Application.Commands;

public record RegisterAccountCommand(string? Email, string? Password) : IRequest<AccountDto>;
public record LoginAccountCommand(string? Email, string? Password) : IRequest<AccountDto>;

public sealed class RegisterAccountHandler(IAccountRepository repository, IAccountPasswordHasher passwordHasher)
    : IRequestHandler<RegisterAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(RegisterAccountCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !new EmailAddressAttribute().IsValid(email))
            throw new ApplicationErrorException("Enter a valid email address.", "BAD_USER_INPUT");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 12)
            throw new ApplicationErrorException("Password must be at least 12 characters.", "BAD_USER_INPUT");

        var normalizedEmail = email.ToUpperInvariant();
        if (await repository.FindByNormalizedEmail(normalizedEmail, cancellationToken) is not null)
            throw AccountExists();

        var passwordHash = passwordHasher.Hash(email, request.Password);
        var account = await repository.Create(email, normalizedEmail, passwordHash, cancellationToken);
        if (account is null)
            throw AccountExists();

        return new AccountDto(account.Id, account.Email);
    }

    private static ApplicationErrorException AccountExists() =>
        new("An account with this email already exists.", "ACCOUNT_EXISTS");
}

public sealed class LoginAccountHandler(IAccountRepository repository, IAccountPasswordHasher passwordHasher)
    : IRequestHandler<LoginAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(LoginAccountCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            throw InvalidCredentials();

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var account = await repository.FindByNormalizedEmail(normalizedEmail, cancellationToken);
        if (account is null || !passwordHasher.Verify(account.Email, account.PasswordHash, request.Password))
            throw InvalidCredentials();

        return new AccountDto(account.Id, account.Email);
    }

    private static ApplicationErrorException InvalidCredentials() =>
        new("Invalid email or password.", "UNAUTHENTICATED");
}