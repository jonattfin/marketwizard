using MarketWizard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations
{
    [DbContext(typeof(MarketWizardContext))]
    [Migration("20261211000600_ConvertCronJobSnapshotsToJsonb")]
    public partial class ConvertCronJobSnapshotsToJsonb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "IndexPerformance" TYPE jsonb USING "IndexPerformance"::jsonb""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "TopNews" TYPE jsonb USING "TopNews"::jsonb""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "SectorPerformance" TYPE jsonb USING "SectorPerformance"::jsonb""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "MapPerformance" TYPE jsonb USING "MapPerformance"::jsonb""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "Gainers" TYPE jsonb USING "Gainers"::jsonb""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "Losers" TYPE jsonb USING "Losers"::jsonb""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "TopIndustries" TYPE jsonb USING "TopIndustries"::jsonb""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "WorstIndustries" TYPE jsonb USING "WorstIndustries"::jsonb""");

            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_IndexPerformance_Gin" ON "CronJobs" USING gin ("IndexPerformance")""");
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_TopNews_Gin" ON "CronJobs" USING gin ("TopNews")""");
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_SectorPerformance_Gin" ON "CronJobs" USING gin ("SectorPerformance")""");
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_MapPerformance_Gin" ON "CronJobs" USING gin ("MapPerformance")""");
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_Gainers_Gin" ON "CronJobs" USING gin ("Gainers")""");
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_Losers_Gin" ON "CronJobs" USING gin ("Losers")""");
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_TopIndustries_Gin" ON "CronJobs" USING gin ("TopIndustries")""");
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CronJobs_WorstIndustries_Gin" ON "CronJobs" USING gin ("WorstIndustries")""");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_IndexPerformance_Gin" """);
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_TopNews_Gin" """);
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_SectorPerformance_Gin" """);
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_MapPerformance_Gin" """);
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_Gainers_Gin" """);
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_Losers_Gin" """);
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_TopIndustries_Gin" """);
            migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_CronJobs_WorstIndustries_Gin" """);

            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "IndexPerformance" TYPE text USING "IndexPerformance"::text""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "TopNews" TYPE text USING "TopNews"::text""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "SectorPerformance" TYPE text USING "SectorPerformance"::text""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "MapPerformance" TYPE text USING "MapPerformance"::text""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "Gainers" TYPE text USING "Gainers"::text""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "Losers" TYPE text USING "Losers"::text""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "TopIndustries" TYPE text USING "TopIndustries"::text""");
            migrationBuilder.Sql("""ALTER TABLE "CronJobs" ALTER COLUMN "WorstIndustries" TYPE text USING "WorstIndustries"::text""");
        }

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            new AddFearAndGreedSnapshots().ApplyTargetModel(modelBuilder);
            modelBuilder.Entity("MarketWizard.Infrastructure.Persistence.Entities.CronJob", b =>
            {
                b.Property<string>("Gainers").HasColumnType("jsonb");
                b.Property<string>("IndexPerformance").HasColumnType("jsonb");
                b.Property<string>("Losers").HasColumnType("jsonb");
                b.Property<string>("MapPerformance").HasColumnType("jsonb");
                b.Property<string>("SectorPerformance").HasColumnType("jsonb");
                b.Property<string>("TopIndustries").HasColumnType("jsonb");
                b.Property<string>("TopNews").HasColumnType("jsonb");
                b.Property<string>("WorstIndustries").HasColumnType("jsonb");
            });
        }
    }
}
