using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class UpdtaeEfficency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TargetOfEfficency",
                table: "ProductionPlans",
                newName: "TargetOfEfficiency");

            migrationBuilder.RenameColumn(
                name: "SamOfEfficency",
                table: "ProductionPlans",
                newName: "SamOfEfficiency");

            migrationBuilder.RenameColumn(
                name: "Efficency",
                table: "ProductionPlans",
                newName: "Efficiency");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TargetOfEfficiency",
                table: "ProductionPlans",
                newName: "TargetOfEfficency");

            migrationBuilder.RenameColumn(
                name: "SamOfEfficiency",
                table: "ProductionPlans",
                newName: "SamOfEfficency");

            migrationBuilder.RenameColumn(
                name: "Efficiency",
                table: "ProductionPlans",
                newName: "Efficency");
        }
    }
}
