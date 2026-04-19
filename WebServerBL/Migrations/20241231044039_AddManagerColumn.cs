using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddManagerColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "TrackOutputs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrackOutputs_UserId",
                table: "TrackOutputs",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrackOutputs_AspNetUsers_UserId",
                table: "TrackOutputs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrackOutputs_AspNetUsers_UserId",
                table: "TrackOutputs");

            migrationBuilder.DropIndex(
                name: "IX_TrackOutputs_UserId",
                table: "TrackOutputs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TrackOutputs");
        }
    }
}
