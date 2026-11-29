using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Infrastructure.Migrations;

public partial class AddEtfAndLazyPortfolios
{
    internal void ApplyTargetModel(ModelBuilder modelBuilder) => BuildTargetModel(modelBuilder);
}