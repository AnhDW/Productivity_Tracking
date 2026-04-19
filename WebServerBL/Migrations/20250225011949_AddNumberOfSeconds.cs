using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddNumberOfSeconds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories");

            migrationBuilder.AddColumn<int>(
                name: "NumberOfSeconds",
                table: "TimeColumns",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories",
                column: "TrackOutputId",
                principalTable: "TrackOutputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories");

            migrationBuilder.DropColumn(
                name: "NumberOfSeconds",
                table: "TimeColumns");

            migrationBuilder.AddForeignKey(
                name: "FK_ButtonPressHistories_TrackOutputs_TrackOutputId",
                table: "ButtonPressHistories",
                column: "TrackOutputId",
                principalTable: "TrackOutputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
