using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddProductTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionPlans_Lines_LineId",
                table: "ProductionPlans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductionPlans",
                table: "ProductionPlans");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "ProductionPlans");

            migrationBuilder.RenameColumn(
                name: "LineId",
                table: "ProductionPlans",
                newName: "ProductId");

            migrationBuilder.AddColumn<long>(
                name: "TrackOutputId",
                table: "ProductionPlans",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductionPlans",
                table: "ProductionPlans",
                columns: new[] { "TrackOutputId", "ProductId" });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionPlans_ProductId",
                table: "ProductionPlans",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionPlans_Products_ProductId",
                table: "ProductionPlans",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionPlans_TrackOutputs_TrackOutputId",
                table: "ProductionPlans",
                column: "TrackOutputId",
                principalTable: "TrackOutputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionPlans_Products_ProductId",
                table: "ProductionPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionPlans_TrackOutputs_TrackOutputId",
                table: "ProductionPlans");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductionPlans",
                table: "ProductionPlans");

            migrationBuilder.DropIndex(
                name: "IX_ProductionPlans_ProductId",
                table: "ProductionPlans");

            migrationBuilder.DropColumn(
                name: "TrackOutputId",
                table: "ProductionPlans");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "ProductionPlans",
                newName: "LineId");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Date",
                table: "ProductionPlans",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductionPlans",
                table: "ProductionPlans",
                columns: new[] { "LineId", "Date" });

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionPlans_Lines_LineId",
                table: "ProductionPlans",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
