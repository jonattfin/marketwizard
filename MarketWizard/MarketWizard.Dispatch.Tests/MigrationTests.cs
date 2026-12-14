using MarketWizard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class MigrationTests
{
    [Fact]
    public void AddEtfAndLazyPortfolios_is_discovered_as_an_additive_migration_matching_the_context_model()
    {
        var options = new DbContextOptionsBuilder<MarketWizardContext>()
            .UseNpgsql("Host=localhost;Database=MarketWizard;Username=postgres;Password=postgres")
            .Options;
        using var db = new MarketWizardContext(options);

        Assert.Equal(
            new[]
            {
                "20261125182158_Initial",
                "20261127194500_AddMapPerformance",
                "20261129143000_AddEtfAndLazyPortfolios",
                "20261129163000_AddCronJobDateIndex",
                "20261129172052_AddAccountsAndWatchlists",
                "20261129195220_AddPersonalPortfolios",
                "20261130111251_AddFearAndGreedSnapshots",
                "20261211000600_ConvertCronJobSnapshotsToJsonb",
                "20261211140757_AddStocksAndEtfHoldings",
                "20261211142504_AddSeparatedPortfolioAndLazyEtfRelations",
                "20261211143845_ExpandWatchlistsForStocksAndLazyPortfolios",
                "20261211184222_AddStockOverviewSnapshots"
            },
            db.Database.GetMigrations());

        var migrationsAssembly = db.GetService<IMigrationsAssembly>();
        var migration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261129143000_AddEtfAndLazyPortfolios"],
            db.Database.ProviderName!);
        var createdTables = migration.UpOperations
            .OfType<CreateTableOperation>()
            .Select(operation => operation.Name)
            .OrderBy(name => name)
            .ToArray();
        Assert.Equal(
            new[] { "EtfFunds", "EtfThemes", "LazyPortfolioHoldings", "LazyPortfolios" },
            createdTables);
        Assert.DoesNotContain(migration.UpOperations, operation =>
            operation is DropTableOperation or DropColumnOperation or DeleteDataOperation);

        var indexMigration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261129163000_AddCronJobDateIndex"],
            db.Database.ProviderName!);
        var index = Assert.Single(indexMigration.UpOperations.OfType<CreateIndexOperation>());
        Assert.Equal("CronJobs", index.Table);
        Assert.Equal(new[] { "Date" }, index.Columns);
        Assert.Single(indexMigration.DownOperations.OfType<DropIndexOperation>());

        var previousMigration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261129143000_AddEtfAndLazyPortfolios"],
            db.Database.ProviderName!);
        var cronJobEntityName = "MarketWizard.Infrastructure.Persistence.Entities.CronJob";
        var previousCronJob = previousMigration.TargetModel.FindEntityType(cronJobEntityName)!;
        var indexedCronJob = indexMigration.TargetModel.FindEntityType(cronJobEntityName)!;
        Assert.DoesNotContain(previousCronJob.GetIndexes(), index => index.Properties.Single().Name == "Date");
        Assert.Contains(indexedCronJob.GetIndexes(), index => index.Properties.Single().Name == "Date");

        var watchlistMigration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261129172052_AddAccountsAndWatchlists"],
            db.Database.ProviderName!);
        var watchlistTables = watchlistMigration.UpOperations
            .OfType<CreateTableOperation>()
            .Where(operation => operation.Name is "UserAccounts" or "Watchlists" or "WatchlistItems")
            .Select(operation => operation.Name)
            .OrderBy(name => name)
            .ToArray();
        Assert.Equal(new[] { "UserAccounts", "WatchlistItems", "Watchlists" }, watchlistTables);
        var itemTable = watchlistMigration.UpOperations.OfType<CreateTableOperation>()
            .Single(operation => operation.Name == "WatchlistItems");
        Assert.Contains(itemTable.ForeignKeys, foreignKey =>
            foreignKey.PrincipalTable == "EtfFunds" &&
            foreignKey.Columns.SequenceEqual(new[] { "EtfThemeId", "Isin" }));
        Assert.Contains(watchlistMigration.UpOperations.OfType<CreateIndexOperation>(), index =>
            index.Table == "WatchlistItems" && index.IsUnique &&
            index.Columns.SequenceEqual(new[] { "WatchlistId", "EtfThemeId", "Isin" }));
        Assert.DoesNotContain(watchlistMigration.UpOperations, operation =>
            operation is DropTableOperation or DropColumnOperation or DeleteDataOperation);
        var portfolioMigration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261129195220_AddPersonalPortfolios"],
            db.Database.ProviderName!);
        var portfolioTables = portfolioMigration.UpOperations
            .OfType<CreateTableOperation>()
            .Select(operation => operation.Name)
            .OrderBy(name => name)
            .ToArray();
        Assert.Equal(new[] { "PersonalPortfolios", "PortfolioEtfPurchases" }, portfolioTables);
        var purchaseTable = portfolioMigration.UpOperations.OfType<CreateTableOperation>()
            .Single(operation => operation.Name == "PortfolioEtfPurchases");
        Assert.Contains(purchaseTable.ForeignKeys, foreignKey =>
            foreignKey.PrincipalTable == "EtfFunds" &&
            foreignKey.Columns.SequenceEqual(new[] { "EtfThemeId", "Isin" }));
        Assert.Equal("numeric(18,6)", purchaseTable.Columns.Single(column => column.Name == "PricePerShare").ColumnType);
        Assert.Equal("numeric(18,6)", purchaseTable.Columns.Single(column => column.Name == "Shares").ColumnType);
        Assert.DoesNotContain(portfolioMigration.UpOperations.OfType<CreateIndexOperation>(), index =>
            index.Table == "PortfolioEtfPurchases" && index.IsUnique);
        Assert.DoesNotContain(portfolioMigration.UpOperations, operation =>
            operation is DropTableOperation or DropColumnOperation or DeleteDataOperation);
        var sentimentMigration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261130111251_AddFearAndGreedSnapshots"],
            db.Database.ProviderName!);
        var sentimentTable = Assert.Single(sentimentMigration.UpOperations.OfType<CreateTableOperation>());
        Assert.Equal("FearAndGreedSnapshots", sentimentTable.Name);
        Assert.Equal(new[] { "Date" }, sentimentTable.PrimaryKey!.Columns);
        Assert.Equal(new[] { "Date", "Data" }, sentimentTable.Columns.Select(column => column.Name));
        Assert.DoesNotContain(sentimentMigration.UpOperations, operation =>
            operation is DropTableOperation or DropColumnOperation or DeleteDataOperation);
        var jsonbMigration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261211000600_ConvertCronJobSnapshotsToJsonb"],
            db.Database.ProviderName!);
        var latestMigration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261211184222_AddStockOverviewSnapshots"],
            db.Database.ProviderName!);
        var currentModelShape = GetModelShape(db.Model);
        var migrationModelShape = GetModelShape(latestMigration.TargetModel);
        Assert.Equal(currentModelShape.Length, migrationModelShape.Length);
        for (var modelIndex = 0; modelIndex < currentModelShape.Length; modelIndex++)
            Assert.True(
                currentModelShape[modelIndex] == migrationModelShape[modelIndex],
                $"Model mismatch at {currentModelShape[modelIndex].Split('|')[0]}:{Environment.NewLine}" +
                $"Current: {currentModelShape[modelIndex]}{Environment.NewLine}Migration: {migrationModelShape[modelIndex]}");
    }

    private static string[] GetModelShape(IModel model) => model.GetEntityTypes()
        .OrderBy(entity => entity.Name, StringComparer.Ordinal)
        .Select(entity =>
        {
            var properties = string.Join(";", entity.GetProperties()
                .OrderBy(property => property.Name, StringComparer.Ordinal)
                .Select(property =>
                    $"{property.Name}:{property.GetColumnType()}:{property.IsNullable}:{property.ValueGenerated}"));
            var primaryKey = string.Join(",", entity.FindPrimaryKey()?.Properties.Select(property => property.Name) ?? Array.Empty<string>());
            var indexes = string.Join(";", entity.GetIndexes()
                .OrderBy(index => string.Join(",", index.Properties.Select(property => property.Name)), StringComparer.Ordinal)
                .Select(index => $"{string.Join(",", index.Properties.Select(property => property.Name))}:{index.IsUnique}"));
            var foreignKeys = string.Join(";", entity.GetForeignKeys()
                .OrderBy(foreignKey => string.Join(",", foreignKey.Properties.Select(property => property.Name)), StringComparer.Ordinal)
                .Select(foreignKey =>
                    $"{string.Join(",", foreignKey.Properties.Select(property => property.Name))}:{foreignKey.PrincipalEntityType.Name}:{foreignKey.DeleteBehavior}"));

            return $"{entity.Name}|{entity.GetTableName()}|{properties}|{primaryKey}|{indexes}|{foreignKeys}";
        })
        .ToArray();
}