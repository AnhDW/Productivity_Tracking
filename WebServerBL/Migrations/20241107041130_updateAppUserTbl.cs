using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class updateAppUserTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceCode",
                table: "TrackOutputs");

            migrationBuilder.AddColumn<int>(
                name: "NumberOfSeconds",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberOfSeconds",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "DeviceCode",
                table: "TrackOutputs",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
