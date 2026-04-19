using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class EditTimeColumnTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "EndDate",
                table: "TimeColumns",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "LineId",
                table: "TimeColumns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "StartDate",
                table: "TimeColumns",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.CreateIndex(
                name: "IX_TimeColumns_LineId",
                table: "TimeColumns",
                column: "LineId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeColumns_Lines_LineId",
                table: "TimeColumns",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeColumns_Lines_LineId",
                table: "TimeColumns");

            migrationBuilder.DropIndex(
                name: "IX_TimeColumns_LineId",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "LineId",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "TimeColumns");
        }
    }
}
