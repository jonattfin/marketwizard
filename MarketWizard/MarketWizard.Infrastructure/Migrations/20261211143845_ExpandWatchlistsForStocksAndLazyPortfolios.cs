using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExpandWatchlistsForStocksAndLazyPortfolios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WatchlistEtfs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WatchlistId = table.Column<Guid>(type: "uuid", nullable: false),
                    EtfThemeId = table.Column<int>(type: "integer", nullable: false),
                    Isin = table.Column<long>(type: "bigint", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatchlistEtfs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WatchlistEtfs_EtfFunds_EtfThemeId_Isin",
                        columns: x => new { x.EtfThemeId, x.Isin },
                        principalTable: "EtfFunds",
                        principalColumns: new[] { "EtfThemeId", "Isin" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WatchlistEtfs_Watchlists_WatchlistId",
                        column: x => x.WatchlistId,
                        principalTable: "Watchlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WatchlistLazyPortfolios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WatchlistId = table.Column<Guid>(type: "uuid", nullable: false),
                    LazyPortfolioId = table.Column<int>(type: "integer", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatchlistLazyPortfolios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WatchlistLazyPortfolios_LazyPortfolios_LazyPortfolioId",
                        column: x => x.LazyPortfolioId,
                        principalTable: "LazyPortfolios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WatchlistLazyPortfolios_Watchlists_WatchlistId",
                        column: x => x.WatchlistId,
                        principalTable: "Watchlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WatchlistStocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WatchlistId = table.Column<Guid>(type: "uuid", nullable: false),
                    StockSymbol = table.Column<string>(type: "text", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatchlistStocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WatchlistStocks_Stocks_StockSymbol",
                        column: x => x.StockSymbol,
                        principalTable: "Stocks",
                        principalColumn: "Symbol",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WatchlistStocks_Watchlists_WatchlistId",
                        column: x => x.WatchlistId,
                        principalTable: "Watchlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistEtfs_EtfThemeId_Isin",
                table: "WatchlistEtfs",
                columns: new[] { "EtfThemeId", "Isin" });

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistEtfs_WatchlistId_EtfThemeId_Isin",
                table: "WatchlistEtfs",
                columns: new[] { "WatchlistId", "EtfThemeId", "Isin" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistLazyPortfolios_LazyPortfolioId",
                table: "WatchlistLazyPortfolios",
                column: "LazyPortfolioId");

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistLazyPortfolios_WatchlistId_LazyPortfolioId",
                table: "WatchlistLazyPortfolios",
                columns: new[] { "WatchlistId", "LazyPortfolioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistStocks_StockSymbol",
                table: "WatchlistStocks",
                column: "StockSymbol");

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistStocks_WatchlistId_StockSymbol",
                table: "WatchlistStocks",
                columns: new[] { "WatchlistId", "StockSymbol" },
                unique: true);

            migrationBuilder.Sql(
                """
                INSERT INTO "WatchlistEtfs" ("Id", "WatchlistId", "EtfThemeId", "Isin", "AddedAt")
                SELECT "Id", "WatchlistId", "EtfThemeId", "Isin", "AddedAt"
                FROM "WatchlistItems";
                """);

            migrationBuilder.DropTable(
                name: "WatchlistItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WatchlistItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EtfThemeId = table.Column<int>(type: "integer", nullable: false),
                    WatchlistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Isin = table.Column<long>(type: "bigint", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatchlistItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WatchlistItems_EtfFunds_EtfThemeId_Isin",
                        columns: x => new { x.EtfThemeId, x.Isin },
                        principalTable: "EtfFunds",
                        principalColumns: new[] { "EtfThemeId", "Isin" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WatchlistItems_Watchlists_WatchlistId",
                        column: x => x.WatchlistId,
                        principalTable: "Watchlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistItems_EtfThemeId_Isin",
                table: "WatchlistItems",
                columns: new[] { "EtfThemeId", "Isin" });

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistItems_WatchlistId_EtfThemeId_Isin",
                table: "WatchlistItems",
                columns: new[] { "WatchlistId", "EtfThemeId", "Isin" },
                unique: true);

            migrationBuilder.Sql(
                """
                INSERT INTO "WatchlistItems" ("Id", "WatchlistId", "EtfThemeId", "Isin", "AddedAt")
                SELECT "Id", "WatchlistId", "EtfThemeId", "Isin", "AddedAt"
                FROM "WatchlistEtfs";
                """);

            migrationBuilder.DropTable(
                name: "WatchlistEtfs");

            migrationBuilder.DropTable(
                name: "WatchlistLazyPortfolios");

            migrationBuilder.DropTable(
                name: "WatchlistStocks");
        }
    }
}
