using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class EditDeviceCodeColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceCode",
                table: "ClusterDiagramDetails");

            migrationBuilder.AddColumn<string>(
                name: "DeviceCode",
                table: "TrackOutputs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceCode",
                table: "TrackOutputs");

            migrationBuilder.AddColumn<string>(
                name: "DeviceCode",
                table: "ClusterDiagramDetails",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
