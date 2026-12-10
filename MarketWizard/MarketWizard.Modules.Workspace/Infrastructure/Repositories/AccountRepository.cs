using MarketWizard.Contracts.Interfaces;
using MarketWizard.Contracts.Models;
using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MarketWizard.Modules.Workspace.Infrastructure.Repositories;

public sealed class AccountRepository(MarketWizardContext db) : IAccountRepository
{
    public async Task<AccountCredentialsDto?> FindByNormalizedEmail(
        string normalizedEmail,
        CancellationToken cancellationToken = default)
    {
        var account = await db.UserAccounts.AsNoTracking()
            .Where(user => user.NormalizedEmail == normalizedEmail)
            .Select(user => new AccountCredentialsDto(user.Id, user.Email, user.PasswordHash))
            .SingleOrDefaultAsync(cancellationToken);

        return account;
    }

    public async Task<AccountCredentialsDto?> Create(
        string email,
        string normalizedEmail,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        var account = new UserAccount
        {
            Email = email,
            NormalizedEmail = normalizedEmail,
            PasswordHash = passwordHash
        };
        db.UserAccounts.Add(account);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_UserAccounts_NormalizedEmail"
        })
        {
            return null;
        }

        return new AccountCredentialsDto(account.Id, account.Email, account.PasswordHash);
    }
}