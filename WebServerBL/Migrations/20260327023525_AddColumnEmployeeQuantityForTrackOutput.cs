using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnEmployeeQuantityForTrackOutput : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs");

            migrationBuilder.AlterColumn<long>(
                name: "ClusterDiagramId",
                table: "TrackOutputs",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<decimal>(
                name: "EmployeeQuantity",
                table: "TrackOutputs",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs",
                column: "ClusterDiagramId",
                principalTable: "ClusterDiagrams",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs");

            migrationBuilder.DropColumn(
                name: "EmployeeQuantity",
                table: "TrackOutputs");

            migrationBuilder.AlterColumn<long>(
                name: "ClusterDiagramId",
                table: "TrackOutputs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs",
                column: "ClusterDiagramId",
                principalTable: "ClusterDiagrams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
