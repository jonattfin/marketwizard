namespace MarketWizard.Contracts.Initialization;

public interface IDatabaseSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}