using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStockOverviewSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StockOverviewSnapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StockSymbol = table.Column<string>(type: "text", nullable: false),
                    MarketCapitalization = table.Column<double>(type: "double precision", nullable: true),
                    DividendYield = table.Column<double>(type: "double precision", nullable: true),
                    PriceToEarningsTtm = table.Column<double>(type: "double precision", nullable: true),
                    BasicEpsTtm = table.Column<double>(type: "double precision", nullable: true),
                    NetIncome = table.Column<double>(type: "double precision", nullable: true),
                    Revenue = table.Column<double>(type: "double precision", nullable: true),
                    SharesFloat = table.Column<double>(type: "double precision", nullable: true),
                    Beta1y = table.Column<double>(type: "double precision", nullable: true),
                    NextReportDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReportPeriod = table.Column<string>(type: "text", nullable: true),
                    EpsEstimate = table.Column<double>(type: "double precision", nullable: true),
                    RevenueEstimate = table.Column<double>(type: "double precision", nullable: true),
                    EmployeeCount = table.Column<int>(type: "integer", nullable: true),
                    EmployeeChange = table.Column<double>(type: "double precision", nullable: true),
                    RevenuePerEmployee = table.Column<double>(type: "double precision", nullable: true),
                    NetIncomePerEmployee = table.Column<double>(type: "double precision", nullable: true),
                    Ceo = table.Column<string>(type: "text", nullable: true),
                    Headquarters = table.Column<string>(type: "text", nullable: true),
                    FoundedYear = table.Column<int>(type: "integer", nullable: true),
                    IpoDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Website = table.Column<string>(type: "text", nullable: true),
                    CfiCode = table.Column<string>(type: "text", nullable: true),
                    Isin = table.Column<string>(type: "text", nullable: true),
                    DataSource = table.Column<string>(type: "text", nullable: true),
                    AsOf = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOverviewSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockOverviewSnapshots_Stocks_StockSymbol",
                        column: x => x.StockSymbol,
                        principalTable: "Stocks",
                        principalColumn: "Symbol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockOverviewSnapshots_StockSymbol_AsOf",
                table: "StockOverviewSnapshots",
                columns: new[] { "StockSymbol", "AsOf" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockOverviewSnapshots");
        }
    }
}
