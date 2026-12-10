using MarketWizard.Infrastructure.Persistence;
using MarketWizard.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("MARKETWIZARD_TEST_POSTGRES")))
            Skip = "Set MARKETWIZARD_TEST_POSTGRES to a PostgreSQL connection string to run this integration test.";
    }
}

public class PostgreSqlMigrationTests
{
    [PostgreSqlFact]
    public async Task Migrations_upgrade_repeatably_and_preserve_existing_rows()
    {
        var connectionString = Environment.GetEnvironmentVariable("MARKETWIZARD_TEST_POSTGRES")!;
        var schema = $"marketwizard_migration_test_{Guid.NewGuid():N}";
        await using var adminConnection = new NpgsqlConnection(connectionString);
        await adminConnection.OpenAsync();
        await using (var createSchema = new NpgsqlCommand($"CREATE SCHEMA \"{schema}\"", adminConnection))
            await createSchema.ExecuteNonQueryAsync();

        try
        {
            var scopedConnectionString = new NpgsqlConnectionStringBuilder(connectionString)
            {
                SearchPath = schema
            }.ConnectionString;
            var options = new DbContextOptionsBuilder<MarketWizardContext>()
                .UseNpgsql(scopedConnectionString)
                .Options;

            await using var db = new MarketWizardContext(options);
            var migrator = db.GetService<IMigrator>();
            await migrator.MigrateAsync("20261127194500_AddMapPerformance");

            var cronJobId = Guid.NewGuid();
            db.CronJobs.Add(new CronJob
            {
                Id = cronJobId,
                Date = DateTime.UtcNow,
                MapPerformance = "preserve this row"
            });
            await db.SaveChangesAsync();

            await db.Database.MigrateAsync();
            await db.Database.MigrateAsync();

            var savedJob = await db.CronJobs.AsNoTracking().SingleAsync(job => job.Id == cronJobId);
            Assert.Equal("preserve this row", savedJob.MapPerformance);
            Assert.Equal(
                new[] { "20261125182158_Initial", "20261127194500_AddMapPerformance", "20261129143000_AddEtfAndLazyPortfolios", "20261129163000_AddCronJobDateIndex", "20261129172052_AddAccountsAndWatchlists", "20261129195220_AddPersonalPortfolios" },
                await db.Database.GetAppliedMigrationsAsync());
            Assert.True(await db.Database.CanConnectAsync());
        }
        finally
        {
            await using var dropSchema = new NpgsqlCommand($"DROP SCHEMA \"{schema}\" CASCADE", adminConnection);
            await dropSchema.ExecuteNonQueryAsync();
        }
    }
}