using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddLineIdInOutputBoxTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LineId",
                table: "OutputBoxes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProductionPlans",
                columns: table => new
                {
                    LineId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    StartNumber = table.Column<int>(type: "int", nullable: false),
                    EndNumber = table.Column<int>(type: "int", nullable: false),
                    NormOutput = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionPlans", x => new { x.LineId, x.Date });
                });

            migrationBuilder.CreateIndex(
                name: "IX_OutputBoxes_LineId",
                table: "OutputBoxes",
                column: "LineId");

            migrationBuilder.AddForeignKey(
                name: "FK_OutputBoxes_Lines_LineId",
                table: "OutputBoxes",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OutputBoxes_Lines_LineId",
                table: "OutputBoxes");

            migrationBuilder.DropTable(
                name: "ProductionPlans");

            migrationBuilder.DropIndex(
                name: "IX_OutputBoxes_LineId",
                table: "OutputBoxes");

            migrationBuilder.DropColumn(
                name: "LineId",
                table: "OutputBoxes");
        }
    }
}
