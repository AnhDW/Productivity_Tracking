using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddLightsSignalsHistoriesTbl2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LightsSignalsHistory_LightBoxes_DeviceIp",
                table: "LightsSignalsHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_LightsSignalsHistory_LightSignals_LightSignalId",
                table: "LightsSignalsHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightSignal_LightBoxes_DeviceIp",
                table: "RecordLightSignal");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightSignal_LightSignals_LightSignalId",
                table: "RecordLightSignal");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecordLightSignal",
                table: "RecordLightSignal");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LightsSignalsHistory",
                table: "LightsSignalsHistory");

            migrationBuilder.RenameTable(
                name: "RecordLightSignal",
                newName: "RecordLightsSignals");

            migrationBuilder.RenameTable(
                name: "LightsSignalsHistory",
                newName: "LightsSignalsHistories");

            migrationBuilder.RenameIndex(
                name: "IX_RecordLightSignal_LightSignalId",
                table: "RecordLightsSignals",
                newName: "IX_RecordLightsSignals_LightSignalId");

            migrationBuilder.RenameIndex(
                name: "IX_LightsSignalsHistory_LightSignalId",
                table: "LightsSignalsHistories",
                newName: "IX_LightsSignalsHistories_LightSignalId");

            migrationBuilder.RenameIndex(
                name: "IX_LightsSignalsHistory_DeviceIp",
                table: "LightsSignalsHistories",
                newName: "IX_LightsSignalsHistories_DeviceIp");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecordLightsSignals",
                table: "RecordLightsSignals",
                columns: new[] { "DeviceIp", "LightSignalId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_LightsSignalsHistories",
                table: "LightsSignalsHistories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LightsSignalsHistories_LightBoxes_DeviceIp",
                table: "LightsSignalsHistories",
                column: "DeviceIp",
                principalTable: "LightBoxes",
                principalColumn: "IpDevice",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LightsSignalsHistories_LightSignals_LightSignalId",
                table: "LightsSignalsHistories",
                column: "LightSignalId",
                principalTable: "LightSignals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LightsSignalsHistories_LightBoxes_DeviceIp",
                table: "LightsSignalsHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_LightsSignalsHistories_LightSignals_LightSignalId",
                table: "LightsSignalsHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightsSignals_LightBoxes_DeviceIp",
                table: "RecordLightsSignals");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordLightsSignals_LightSignals_LightSignalId",
                table: "RecordLightsSignals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecordLightsSignals",
                table: "RecordLightsSignals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LightsSignalsHistories",
                table: "LightsSignalsHistories");

            migrationBuilder.RenameTable(
                name: "RecordLightsSignals",
                newName: "RecordLightSignal");

            migrationBuilder.RenameTable(
                name: "LightsSignalsHistories",
                newName: "LightsSignalsHistory");

            migrationBuilder.RenameIndex(
                name: "IX_RecordLightsSignals_LightSignalId",
                table: "RecordLightSignal",
                newName: "IX_RecordLightSignal_LightSignalId");

            migrationBuilder.RenameIndex(
                name: "IX_LightsSignalsHistories_LightSignalId",
                table: "LightsSignalsHistory",
                newName: "IX_LightsSignalsHistory_LightSignalId");

            migrationBuilder.RenameIndex(
                name: "IX_LightsSignalsHistories_DeviceIp",
                table: "LightsSignalsHistory",
                newName: "IX_LightsSignalsHistory_DeviceIp");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecordLightSignal",
                table: "RecordLightSignal",
                columns: new[] { "DeviceIp", "LightSignalId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_LightsSignalsHistory",
                table: "LightsSignalsHistory",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LightsSignalsHistory_LightBoxes_DeviceIp",
                table: "LightsSignalsHistory",
                column: "DeviceIp",
                principalTable: "LightBoxes",
                principalColumn: "IpDevice",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LightsSignalsHistory_LightSignals_LightSignalId",
                table: "LightsSignalsHistory",
                column: "LightSignalId",
                principalTable: "LightSignals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
    }
}
