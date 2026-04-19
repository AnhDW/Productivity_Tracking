using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddLightsSignalsHistoriesTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightsSignals_LightBoxes_DeviceIp",
                table: "RecordLightsSignals");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightsSignals_LightSignals_LightSignalId",
                table: "RecordLightsSignals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecordLightsSignals",
                table: "RecordLightsSignals");

            migrationBuilder.RenameTable(
                name: "RecordLightsSignals",
                newName: "RecordLightSignal");

            migrationBuilder.RenameIndex(
                name: "IX_RecordLightsSignals_LightSignalId",
                table: "RecordLightSignal",
                newName: "IX_RecordLightSignal_LightSignalId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecordLightSignal",
                table: "RecordLightSignal",
                columns: new[] { "DeviceIp", "LightSignalId" });

            migrationBuilder.CreateTable(
                name: "LightsSignalsHistory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceIp = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LightSignalId = table.Column<int>(type: "int", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LightsSignalsHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LightsSignalsHistory_LightBoxes_DeviceIp",
                        column: x => x.DeviceIp,
                        principalTable: "LightBoxes",
                        principalColumn: "IpDevice",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LightsSignalsHistory_LightSignals_LightSignalId",
                        column: x => x.LightSignalId,
                        principalTable: "LightSignals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LightsSignalsHistory_DeviceIp",
                table: "LightsSignalsHistory",
                column: "DeviceIp");

            migrationBuilder.CreateIndex(
                name: "IX_LightsSignalsHistory_LightSignalId",
                table: "LightsSignalsHistory",
                column: "LightSignalId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecordLightSignal_LightBoxes_DeviceIp",
                table: "RecordLightSignal",
                column: "DeviceIp",
                principalTable: "LightBoxes",
                principalColumn: "IpDevice",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecordLightSignal_LightSignals_LightSignalId",
                table: "RecordLightSignal",
                column: "LightSignalId",
                principalTable: "LightSignals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightSignal_LightBoxes_DeviceIp",
                table: "RecordLightSignal");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightSignal_LightSignals_LightSignalId",
                table: "RecordLightSignal");

            migrationBuilder.DropTable(
                name: "LightsSignalsHistory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecordLightSignal",
                table: "RecordLightSignal");

            migrationBuilder.RenameTable(
                name: "RecordLightSignal",
                newName: "RecordLightsSignals");

            migrationBuilder.RenameIndex(
                name: "IX_RecordLightSignal_LightSignalId",
                table: "RecordLightsSignals",
                newName: "IX_RecordLightsSignals_LightSignalId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecordLightsSignals",
                table: "RecordLightsSignals",
                columns: new[] { "DeviceIp", "LightSignalId" });

            migrationBuilder.AddForeignKey(
                name: "FK_RecordLightsSignals_LightBoxes_DeviceIp",
                table: "RecordLightsSignals",
                column: "DeviceIp",
                principalTable: "LightBoxes",
                principalColumn: "IpDevice",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecordLightsSignals_LightSignals_LightSignalId",
                table: "RecordLightsSignals",
                column: "LightSignalId",
                principalTable: "LightSignals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
