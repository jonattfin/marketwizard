using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStocksAndEtfHoldings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stocks",
                columns: table => new
                {
                    Symbol = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Exchange = table.Column<string>(type: "text", nullable: false),
                    Sector = table.Column<string>(type: "text", nullable: false),
                    Industry = table.Column<string>(type: "text", nullable: false),
                    Currency = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ImageUrl = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stocks", x => x.Symbol);
                });

            migrationBuilder.CreateTable(
                name: "EtfStockHoldings",
                columns: table => new
                {
                    EtfThemeId = table.Column<int>(type: "integer", nullable: false),
                    Isin = table.Column<long>(type: "bigint", nullable: false),
                    StockSymbol = table.Column<string>(type: "text", nullable: false),
                    Weight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtfStockHoldings", x => new { x.EtfThemeId, x.Isin, x.StockSymbol });
                    table.ForeignKey(
                        name: "FK_EtfStockHoldings_EtfFunds_EtfThemeId_Isin",
                        columns: x => new { x.EtfThemeId, x.Isin },
                        principalTable: "EtfFunds",
                        principalColumns: new[] { "EtfThemeId", "Isin" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EtfStockHoldings_Stocks_StockSymbol",
                        column: x => x.StockSymbol,
                        principalTable: "Stocks",
                        principalColumn: "Symbol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EtfStockHoldings_StockSymbol",
                table: "EtfStockHoldings",
                column: "StockSymbol");

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_Name",
                table: "Stocks",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EtfStockHoldings");

            migrationBuilder.DropTable(
                name: "Stocks");
        }
    }
}
