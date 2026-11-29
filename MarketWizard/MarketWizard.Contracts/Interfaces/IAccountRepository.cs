using MarketWizard.Contracts.Models;

namespace MarketWizard.Contracts.Interfaces;

public interface IAccountRepository
{
    Task<AccountCredentialsDto?> FindByNormalizedEmail(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<AccountCredentialsDto?> Create(string email, string normalizedEmail, string passwordHash, CancellationToken cancellationToken = default);
}