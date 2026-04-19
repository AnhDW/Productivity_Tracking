using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddColorOfProportionTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLine_AspNetUsers_UserId",
                table: "UserLine");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLine_Lines_LineId",
                table: "UserLine");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLine",
                table: "UserLine");

            migrationBuilder.RenameTable(
                name: "UserLine",
                newName: "UserLines");

            migrationBuilder.RenameIndex(
                name: "IX_UserLine_UserId",
                table: "UserLines",
                newName: "IX_UserLines_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLine_LineId",
                table: "UserLines",
                newName: "IX_UserLines_LineId");

            migrationBuilder.AddColumn<string>(
                name: "ColorCode",
                table: "Lines",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ColorCode",
                table: "Details",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLines",
                table: "UserLines",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "colorOfProportions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartingRate = table.Column<int>(type: "int", nullable: false),
                    EndingRate = table.Column<int>(type: "int", nullable: false),
                    ColorCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_colorOfProportions", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_UserLines_AspNetUsers_UserId",
                table: "UserLines",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLines_Lines_LineId",
                table: "UserLines",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLines_AspNetUsers_UserId",
                table: "UserLines");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLines_Lines_LineId",
                table: "UserLines");

            migrationBuilder.DropTable(
                name: "colorOfProportions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLines",
                table: "UserLines");

            migrationBuilder.DropColumn(
                name: "ColorCode",
                table: "Lines");

            migrationBuilder.DropColumn(
                name: "ColorCode",
                table: "Details");

            migrationBuilder.RenameTable(
                name: "UserLines",
                newName: "UserLine");

            migrationBuilder.RenameIndex(
                name: "IX_UserLines_UserId",
                table: "UserLine",
                newName: "IX_UserLine_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLines_LineId",
                table: "UserLine",
                newName: "IX_UserLine_LineId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLine",
                table: "UserLine",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLine_AspNetUsers_UserId",
                table: "UserLine",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLine_Lines_LineId",
                table: "UserLine",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
