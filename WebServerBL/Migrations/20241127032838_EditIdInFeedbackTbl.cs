using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class EditIdInFeedbackTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Xóa các ràng buộc liên quan đến cột Id (nếu có)
            migrationBuilder.DropPrimaryKey(
                name: "PK_Feedbacks",
                table: "Feedbacks");

            // Thay đổi kiểu dữ liệu của cột Id
            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Feedbacks",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            // Thêm lại khóa chính cho cột Id
            migrationBuilder.AddPrimaryKey(
                name: "PK_Feedbacks",
                table: "Feedbacks",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Xóa các ràng buộc liên quan đến cột Id (nếu có)
            migrationBuilder.DropPrimaryKey(
                name: "PK_Feedbacks",
                table: "Feedbacks");


            // Khôi phục kiểu dữ liệu của cột Id về int
            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Feedbacks",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            // Thêm lại khóa chính cho cột Id
            migrationBuilder.AddPrimaryKey(
                name: "PK_Feedbacks",
                table: "Feedbacks",
                column: "Id");
        }
    }

}
