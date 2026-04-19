using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddTagetOutput1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NormOutput",
                table: "ProductionPlans",
                newName: "TagetOutput");

            migrationBuilder.AddColumn<int>(
                name: "Output",
                table: "ProductionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Output",
                table: "ProductionPlans");

            migrationBuilder.RenameColumn(
                name: "TagetOutput",
                table: "ProductionPlans",
                newName: "NormOutput");
        }
    }
}
