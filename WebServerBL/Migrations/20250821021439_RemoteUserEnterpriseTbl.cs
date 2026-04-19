using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class RemoteUserEnterpriseTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserEnterprises_AspNetUsers_UserId",
                table: "UserEnterprises");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEnterprises_Enterprises_EnterpriseId",
                table: "UserEnterprises");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserEnterprises",
                table: "UserEnterprises");

            migrationBuilder.RenameTable(
                name: "UserEnterprises",
                newName: "UserEnterprise");

            migrationBuilder.RenameIndex(
                name: "IX_UserEnterprises_EnterpriseId",
                table: "UserEnterprise",
                newName: "IX_UserEnterprise_EnterpriseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserEnterprise",
                table: "UserEnterprise",
                columns: new[] { "UserId", "EnterpriseId" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserEnterprise_AspNetUsers_UserId",
                table: "UserEnterprise",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserEnterprise_Enterprises_EnterpriseId",
                table: "UserEnterprise",
                column: "EnterpriseId",
                principalTable: "Enterprises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserEnterprise_AspNetUsers_UserId",
                table: "UserEnterprise");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEnterprise_Enterprises_EnterpriseId",
                table: "UserEnterprise");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserEnterprise",
                table: "UserEnterprise");

            migrationBuilder.RenameTable(
                name: "UserEnterprise",
                newName: "UserEnterprises");

            migrationBuilder.RenameIndex(
                name: "IX_UserEnterprise_EnterpriseId",
                table: "UserEnterprises",
                newName: "IX_UserEnterprises_EnterpriseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserEnterprises",
                table: "UserEnterprises",
                columns: new[] { "UserId", "EnterpriseId" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserEnterprises_AspNetUsers_UserId",
                table: "UserEnterprises",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserEnterprises_Enterprises_EnterpriseId",
                table: "UserEnterprises",
                column: "EnterpriseId",
                principalTable: "Enterprises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
