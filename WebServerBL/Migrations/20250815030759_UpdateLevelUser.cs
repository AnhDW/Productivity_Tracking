using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLevelUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnterpriseId",
                table: "Lines",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Enterprises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enterprises", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserEnterprises",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EnterpriseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserEnterprises", x => new { x.UserId, x.EnterpriseId });
                    table.ForeignKey(
                        name: "FK_UserEnterprises_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserEnterprises_Enterprises_EnterpriseId",
                        column: x => x.EnterpriseId,
                        principalTable: "Enterprises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lines_EnterpriseId",
                table: "Lines",
                column: "EnterpriseId");

            migrationBuilder.CreateIndex(
                name: "IX_UserEnterprises_EnterpriseId",
                table: "UserEnterprises",
                column: "EnterpriseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lines_Enterprises_EnterpriseId",
                table: "Lines",
                column: "EnterpriseId",
                principalTable: "Enterprises",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lines_Enterprises_EnterpriseId",
                table: "Lines");

            migrationBuilder.DropTable(
                name: "UserEnterprises");

            migrationBuilder.DropTable(
                name: "Enterprises");

            migrationBuilder.DropIndex(
                name: "IX_Lines_EnterpriseId",
                table: "Lines");

            migrationBuilder.DropColumn(
                name: "EnterpriseId",
                table: "Lines");
        }
    }
}
