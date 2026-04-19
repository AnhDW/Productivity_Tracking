using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class EditTimeColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeColumns_TrackOutputs_TrackOutputId",
                table: "TimeColumns");

            migrationBuilder.DropIndex(
                name: "IX_TimeColumns_TrackOutputId",
                table: "TimeColumns");

            migrationBuilder.DropColumn(
                name: "TrackOutputId",
                table: "TimeColumns");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "TrackOutputId",
                table: "TimeColumns",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_TimeColumns_TrackOutputId",
                table: "TimeColumns",
                column: "TrackOutputId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeColumns_TrackOutputs_TrackOutputId",
                table: "TimeColumns",
                column: "TrackOutputId",
                principalTable: "TrackOutputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
