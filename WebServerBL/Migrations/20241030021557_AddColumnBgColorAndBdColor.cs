using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnBgColorAndBdColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ColorCode",
                table: "Lines",
                newName: "BorderColor");

            migrationBuilder.RenameColumn(
                name: "ColorCode",
                table: "Details",
                newName: "BorderColor");

            migrationBuilder.AddColumn<string>(
                name: "BackgroundColor",
                table: "Lines",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BackgroundColor",
                table: "Details",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackgroundColor",
                table: "Lines");

            migrationBuilder.DropColumn(
                name: "BackgroundColor",
                table: "Details");

            migrationBuilder.RenameColumn(
                name: "BorderColor",
                table: "Lines",
                newName: "ColorCode");

            migrationBuilder.RenameColumn(
                name: "BorderColor",
                table: "Details",
                newName: "ColorCode");
        }
    }
}
