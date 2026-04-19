using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPingColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPing",
                table: "ColorOfProportions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPing",
                table: "ColorOfProportions");
        }
    }
}
