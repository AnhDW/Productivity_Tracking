using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddEfficency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Efficency",
                table: "ProductionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SamOfEfficency",
                table: "ProductionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TargetOfEfficency",
                table: "ProductionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Efficency",
                table: "ProductionPlans");

            migrationBuilder.DropColumn(
                name: "SamOfEfficency",
                table: "ProductionPlans");

            migrationBuilder.DropColumn(
                name: "TargetOfEfficency",
                table: "ProductionPlans");
        }
    }
}
