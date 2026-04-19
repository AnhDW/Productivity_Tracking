using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class DeleteMapBox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MapBoxes_ClusterDiagramDetails_ClusterDiagramDetailId",
                table: "MapBoxes");

            migrationBuilder.DropForeignKey(
                name: "FK_MapBoxes_OutputBoxes_DiviceCode",
                table: "MapBoxes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MapBoxes",
                table: "MapBoxes");

            migrationBuilder.RenameTable(
                name: "MapBoxes",
                newName: "MapBox");

            migrationBuilder.RenameIndex(
                name: "IX_MapBoxes_ClusterDiagramDetailId",
                table: "MapBox",
                newName: "IX_MapBox_ClusterDiagramDetailId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MapBox",
                table: "MapBox",
                columns: new[] { "DiviceCode", "ClusterDiagramDetailId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MapBox_ClusterDiagramDetails_ClusterDiagramDetailId",
                table: "MapBox",
                column: "ClusterDiagramDetailId",
                principalTable: "ClusterDiagramDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MapBox_ClusterDiagramDetails_ClusterDiagramDetailId",
                table: "MapBox");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MapBox",
                table: "MapBox");

            migrationBuilder.RenameTable(
                name: "MapBox",
                newName: "MapBoxes");

            migrationBuilder.RenameIndex(
                name: "IX_MapBox_ClusterDiagramDetailId",
                table: "MapBoxes",
                newName: "IX_MapBoxes_ClusterDiagramDetailId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MapBoxes",
                table: "MapBoxes",
                columns: new[] { "DiviceCode", "ClusterDiagramDetailId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MapBoxes_ClusterDiagramDetails_ClusterDiagramDetailId",
                table: "MapBoxes",
                column: "ClusterDiagramDetailId",
                principalTable: "ClusterDiagramDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MapBoxes_OutputBoxes_DiviceCode",
                table: "MapBoxes",
                column: "DiviceCode",
                principalTable: "OutputBoxes",
                principalColumn: "DeviceCode",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
