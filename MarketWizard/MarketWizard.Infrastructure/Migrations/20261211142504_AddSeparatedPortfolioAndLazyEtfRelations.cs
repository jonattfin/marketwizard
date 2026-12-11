using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeparatedPortfolioAndLazyEtfRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LazyPortfolioEtfs",
                columns: table => new
                {
                    LazyPortfolioId = table.Column<int>(type: "integer", nullable: false),
                    EtfThemeId = table.Column<int>(type: "integer", nullable: false),
                    Isin = table.Column<long>(type: "bigint", nullable: false),
                    Weight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LazyPortfolioEtfs", x => new { x.LazyPortfolioId, x.EtfThemeId, x.Isin });
                    table.ForeignKey(
                        name: "FK_LazyPortfolioEtfs_EtfFunds_EtfThemeId_Isin",
                        columns: x => new { x.EtfThemeId, x.Isin },
                        principalTable: "EtfFunds",
                        principalColumns: new[] { "EtfThemeId", "Isin" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LazyPortfolioEtfs_LazyPortfolios_LazyPortfolioId",
                        column: x => x.LazyPortfolioId,
                        principalTable: "LazyPortfolios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PortfolioStockPurchases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PortfolioId = table.Column<Guid>(type: "uuid", nullable: false),
                    StockSymbol = table.Column<string>(type: "text", nullable: false),
                    PricePerShare = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    Shares = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioStockPurchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PortfolioStockPurchases_PersonalPortfolios_PortfolioId",
                        column: x => x.PortfolioId,
                        principalTable: "PersonalPortfolios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PortfolioStockPurchases_Stocks_StockSymbol",
                        column: x => x.StockSymbol,
                        principalTable: "Stocks",
                        principalColumn: "Symbol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LazyPortfolioEtfs_EtfThemeId_Isin",
                table: "LazyPortfolioEtfs",
                columns: new[] { "EtfThemeId", "Isin" });

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioStockPurchases_PortfolioId",
                table: "PortfolioStockPurchases",
                column: "PortfolioId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioStockPurchases_StockSymbol",
                table: "PortfolioStockPurchases",
                column: "StockSymbol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LazyPortfolioEtfs");

            migrationBuilder.DropTable(
                name: "PortfolioStockPurchases");
        }
    }
}
