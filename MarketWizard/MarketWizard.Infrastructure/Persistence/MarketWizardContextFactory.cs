using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MarketWizard.Infrastructure.Persistence;

public sealed class MarketWizardContextFactory : IDesignTimeDbContextFactory<MarketWizardContext>
{
    public MarketWizardContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__MarketWizard")
            ?? "Host=localhost;Database=MarketWizard;Username=postgres";
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new MarketWizardContext(options);
    }
}