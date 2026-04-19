using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerBL.Migrations
{
    /// <inheritdoc />
    public partial class AddFeedbackTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs");

            migrationBuilder.CreateTable(
                name: "Feedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackOutputId = table.Column<long>(type: "bigint", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Feedbacks_TrackOutputs_TrackOutputId",
                        column: x => x.TrackOutputId,
                        principalTable: "TrackOutputs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_TrackOutputId",
                table: "Feedbacks",
                column: "TrackOutputId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs",
                column: "ClusterDiagramId",
                principalTable: "ClusterDiagrams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs");

            migrationBuilder.DropTable(
                name: "Feedbacks");

            migrationBuilder.AddForeignKey(
                name: "FK_TrackOutputs_ClusterDiagrams_ClusterDiagramId",
                table: "TrackOutputs",
                column: "ClusterDiagramId",
                principalTable: "ClusterDiagrams",
                principalColumn: "Id");
        }
    }
}
