namespace MarketWizard.Contracts.Interfaces;

public interface IAccountPasswordHasher
{
    string Hash(string email, string password);
    bool Verify(string email, string passwordHash, string password);
}