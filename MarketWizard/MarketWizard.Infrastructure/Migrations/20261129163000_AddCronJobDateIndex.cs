using MarketWizard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MarketWizard.Infrastructure.Migrations;

[DbContext(typeof(MarketWizardContext))]
[Migration("20261129163000_AddCronJobDateIndex")]
public class AddCronJobDateIndex : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(name: "IX_CronJobs_Date", table: "CronJobs", column: "Date");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_CronJobs_Date", table: "CronJobs");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        new AddEtfAndLazyPortfolios().ApplyTargetModel(modelBuilder);
        modelBuilder.Entity("MarketWizard.Infrastructure.Persistence.Entities.CronJob", b => b.HasIndex("Date"));
    }
}