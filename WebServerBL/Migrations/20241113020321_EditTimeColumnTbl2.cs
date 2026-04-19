using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class EditTimeColumnTbl2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeColumns_Lines_LineId",
                table: "TimeColumns");

            migrationBuilder.AlterColumn<int>(
                name: "LineId",
                table: "TimeColumns",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TimeColumns_Lines_LineId",
                table: "TimeColumns",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeColumns_Lines_LineId",
                table: "TimeColumns");

            migrationBuilder.AlterColumn<int>(
                name: "LineId",
                table: "TimeColumns",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeColumns_Lines_LineId",
                table: "TimeColumns",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id");
        }
    }
}
