using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations;

public partial class AddEtfAndLazyPortfolios : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EtfThemes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Theme = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                ImageUrl = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_EtfThemes", x => x.Id));

        migrationBuilder.CreateTable(
            name: "LazyPortfolios",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                OneDay = table.Column<double>(type: "double precision", nullable: false),
                Ytd = table.Column<double>(type: "double precision", nullable: false),
                DividendYield = table.Column<double>(type: "double precision", nullable: false),
                PerformanceRank = table.Column<int>(type: "integer", nullable: false),
                MaxDrawdown = table.Column<double>(type: "double precision", nullable: false),
                ExpenseRatio = table.Column<double>(type: "double precision", nullable: false),
                SharpeRatio = table.Column<double>(type: "double precision", nullable: false),
                IsSampleData = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_LazyPortfolios", x => x.Id));

        migrationBuilder.CreateTable(
            name: "EtfFunds",
            columns: table => new
            {
                EtfThemeId = table.Column<int>(type: "integer", nullable: false),
                Isin = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                FundSize = table.Column<double>(type: "double precision", nullable: false),
                Ter = table.Column<double>(type: "double precision", nullable: false),
                UseOfProfits = table.Column<string>(type: "text", nullable: false),
                FundDomicile = table.Column<string>(type: "text", nullable: false),
                ReplicationMethod = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EtfFunds", x => new { x.EtfThemeId, x.Isin });
                table.ForeignKey(
                    name: "FK_EtfFunds_EtfThemes_EtfThemeId",
                    column: x => x.EtfThemeId,
                    principalTable: "EtfThemes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LazyPortfolioHoldings",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                LazyPortfolioId = table.Column<int>(type: "integer", nullable: false),
                Weight = table.Column<double>(type: "double precision", nullable: false),
                Ticker = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Themes = table.Column<string>(type: "text", nullable: false),
                Type = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LazyPortfolioHoldings", x => x.Id);
                table.ForeignKey(
                    name: "FK_LazyPortfolioHoldings_LazyPortfolios_LazyPortfolioId",
                    column: x => x.LazyPortfolioId,
                    principalTable: "LazyPortfolios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_EtfThemes_Theme",
            table: "EtfThemes",
            column: "Theme",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_LazyPortfolioHoldings_LazyPortfolioId",
            table: "LazyPortfolioHoldings",
            column: "LazyPortfolioId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "EtfFunds");
        migrationBuilder.DropTable(name: "LazyPortfolioHoldings");
        migrationBuilder.DropTable(name: "EtfThemes");
        migrationBuilder.DropTable(name: "LazyPortfolios");
    }
}