using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BalikMoSinta.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLostReportCommentsAndNotificationTargets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FoundItemId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TargetType",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LostReportComments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LostReportId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEdited = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LostReportComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LostReportComments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LostReportComments_LostReports_LostReportId",
                        column: x => x.LostReportId,
                        principalTable: "LostReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_FoundItemId",
                table: "Notifications",
                column: "FoundItemId");

            migrationBuilder.CreateIndex(
                name: "IX_LostReportComments_LostReportId",
                table: "LostReportComments",
                column: "LostReportId");

            migrationBuilder.CreateIndex(
                name: "IX_LostReportComments_UserId",
                table: "LostReportComments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_FoundItems_FoundItemId",
                table: "Notifications",
                column: "FoundItemId",
                principalTable: "FoundItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_FoundItems_FoundItemId",
                table: "Notifications");

            migrationBuilder.DropTable(
                name: "LostReportComments");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_FoundItemId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "FoundItemId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "TargetType",
                table: "Notifications");
        }
    }
}
