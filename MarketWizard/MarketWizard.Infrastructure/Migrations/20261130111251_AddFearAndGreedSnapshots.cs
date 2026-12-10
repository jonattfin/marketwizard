using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketWizard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFearAndGreedSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FearAndGreedSnapshots",
                columns: table => new
                {
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Data = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FearAndGreedSnapshots", x => x.Date);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FearAndGreedSnapshots");
        }
    }
}
