using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddDayOfWeekInTimeColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Mo",
                table: "TimeColumns",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "Tu",
                table: "TimeColumns",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "We",
                table: "TimeColumns",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "Th",
                table: "TimeColumns",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "Fr",
                table: "TimeColumns",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "Sa",
                table: "TimeColumns",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "Su",
                table: "TimeColumns",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Mo",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "Tu",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "We",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "Th",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "Fr",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "Sa",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "Su",
                table: "TimeColumns");
        }
    }
}
