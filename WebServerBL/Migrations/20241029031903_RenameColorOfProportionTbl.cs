using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class RenameColorOfProportionTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_colorOfProportions",
                table: "colorOfProportions");

            migrationBuilder.RenameTable(
                name: "colorOfProportions",
                newName: "ColorOfProportions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ColorOfProportions",
                table: "ColorOfProportions",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ColorOfProportions",
                table: "ColorOfProportions");

            migrationBuilder.RenameTable(
                name: "ColorOfProportions",
                newName: "colorOfProportions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_colorOfProportions",
                table: "colorOfProportions",
                column: "Id");
        }
    }
}
