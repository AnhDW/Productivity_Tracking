using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddlightBoxTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MapBox");

            migrationBuilder.AddColumn<string>(
                name: "LightBoxIp",
                table: "Clusters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LightBoxes",
                columns: table => new
                {
                    IpDevice = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LightBoxes", x => x.IpDevice);
                });

            migrationBuilder.CreateTable(
                name: "LightSignals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LightSignals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecordLightsSignals",
                columns: table => new
                {
                    DeviceIp = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LightSignalId = table.Column<int>(type: "int", nullable: false),
                    IsLight = table.Column<bool>(type: "bit", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordLightsSignals", x => new { x.DeviceIp, x.LightSignalId });
                    table.ForeignKey(
                        name: "FK_RecordLightsSignals_LightBoxes_DeviceIp",
                        column: x => x.DeviceIp,
                        principalTable: "LightBoxes",
                        principalColumn: "IpDevice",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecordLightsSignals_LightSignals_LightSignalId",
                        column: x => x.LightSignalId,
                        principalTable: "LightSignals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecordLightsSignals_LightSignalId",
                table: "RecordLightsSignals",
                column: "LightSignalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecordLightsSignals");

            migrationBuilder.DropTable(
                name: "LightBoxes");

            migrationBuilder.DropTable(
                name: "LightSignals");

            migrationBuilder.DropColumn(
                name: "LightBoxIp",
                table: "Clusters");

            migrationBuilder.CreateTable(
                name: "MapBox",
                columns: table => new
                {
                    DiviceCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClusterDiagramDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapBox", x => new { x.DiviceCode, x.ClusterDiagramDetailId });
                    table.ForeignKey(
                        name: "FK_MapBox_ClusterDiagramDetails_ClusterDiagramDetailId",
                        column: x => x.ClusterDiagramDetailId,
                        principalTable: "ClusterDiagramDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MapBox_ClusterDiagramDetailId",
                table: "MapBox",
                column: "ClusterDiagramDetailId");
        }
    }
}
