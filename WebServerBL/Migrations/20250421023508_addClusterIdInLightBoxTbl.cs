using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class addClusterIdInLightBoxTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClusterId",
                table: "LightBoxes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LightBoxes_ClusterId",
                table: "LightBoxes",
                column: "ClusterId");

            migrationBuilder.AddForeignKey(
                name: "FK_LightBoxes_Clusters_ClusterId",
                table: "LightBoxes",
                column: "ClusterId",
                principalTable: "Clusters",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LightBoxes_Clusters_ClusterId",
                table: "LightBoxes");

            migrationBuilder.DropIndex(
                name: "IX_LightBoxes_ClusterId",
                table: "LightBoxes");

            migrationBuilder.DropColumn(
                name: "ClusterId",
                table: "LightBoxes");
        }
    }
}
