using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class OnDeleteRestrictInTrackOutput : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories");

            migrationBuilder.AddForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories",
                column: "TrackOutputId",
                principalTable: "TrackOutputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories");

            migrationBuilder.AddForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories",
                column: "TrackOutputId",
                principalTable: "TrackOutputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
