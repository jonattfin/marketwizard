using MarketWizard.Contracts.Exceptions;
using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MarketWizard.Modules.Workspace.Application.Commands;

public record RegisterAccountCommand(string? Email, string? Password) : IRequest<AccountDto>;
public record LoginAccountCommand(string? Email, string? Password) : IRequest<AccountDto>;

public sealed class RegisterAccountHandler(MarketWizardContext db, IAccountPasswordHasher passwordHasher)
    : IRequestHandler<RegisterAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(RegisterAccountCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email!.Trim();

        var normalizedEmail = email.ToUpperInvariant();
        if (await db.UserAccounts.AnyAsync(x => x.NormalizedEmail == normalizedEmail, cancellationToken))
            throw AccountExists();

        var passwordHash = passwordHasher.Hash(email, request.Password!);
        var account = new UserAccount { Email = email, NormalizedEmail = normalizedEmail, PasswordHash = passwordHash };
        db.UserAccounts.Add(account);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_UserAccounts_NormalizedEmail" })
        { throw AccountExists(); }
        return new AccountDto(account.Id, account.Email);
    }

    private static ApplicationErrorException AccountExists() =>
        new("An account with this email already exists.", "ACCOUNT_EXISTS");
}

public sealed class LoginAccountHandler(MarketWizardContext db, IAccountPasswordHasher passwordHasher)
    : IRequestHandler<LoginAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(LoginAccountCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            throw InvalidCredentials();

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var account = await db.UserAccounts.AsNoTracking()
            .Where(x => x.NormalizedEmail == normalizedEmail)
            .Select(x => new { x.Id, x.Email, x.PasswordHash })
            .SingleOrDefaultAsync(cancellationToken);
        if (account is null || !passwordHasher.Verify(account.Email, account.PasswordHash, request.Password))
            throw InvalidCredentials();

        return new AccountDto(account.Id, account.Email);
    }

    private static ApplicationErrorException InvalidCredentials() =>
        new("Invalid email or password.", "UNAUTHENTICATED");
}