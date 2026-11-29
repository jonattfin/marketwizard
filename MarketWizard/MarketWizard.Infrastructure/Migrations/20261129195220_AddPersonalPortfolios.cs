using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPersonalPortfolios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonalPortfolios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalPortfolios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonalPortfolios_UserAccounts_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PortfolioEtfPurchases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PortfolioId = table.Column<Guid>(type: "uuid", nullable: false),
                    EtfThemeId = table.Column<int>(type: "integer", nullable: false),
                    Isin = table.Column<long>(type: "bigint", nullable: false),
                    PricePerShare = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    Shares = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioEtfPurchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PortfolioEtfPurchases_EtfFunds_EtfThemeId_Isin",
                        columns: x => new { x.EtfThemeId, x.Isin },
                        principalTable: "EtfFunds",
                        principalColumns: new[] { "EtfThemeId", "Isin" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PortfolioEtfPurchases_PersonalPortfolios_PortfolioId",
                        column: x => x.PortfolioId,
                        principalTable: "PersonalPortfolios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonalPortfolios_UserId",
                table: "PersonalPortfolios",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioEtfPurchases_EtfThemeId_Isin",
                table: "PortfolioEtfPurchases",
                columns: new[] { "EtfThemeId", "Isin" });

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioEtfPurchases_PortfolioId",
                table: "PortfolioEtfPurchases",
                column: "PortfolioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PortfolioEtfPurchases");

            migrationBuilder.DropTable(
                name: "PersonalPortfolios");
        }
    }
}
