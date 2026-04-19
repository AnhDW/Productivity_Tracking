using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddRevenuesColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Revenues",
                table: "Orders",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Revenues",
                table: "Orders");
        }
    }
}
