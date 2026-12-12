using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BalikMoSinta.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLostReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LostReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    DateLost = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LostReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LostReports_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LostReports_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LostReports_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemImages_LostReportId",
                table: "ItemImages",
                column: "LostReportId");

            migrationBuilder.CreateIndex(
                name: "IX_LostReports_CategoryId",
                table: "LostReports",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_LostReports_LocationId",
                table: "LostReports",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_LostReports_UserId",
                table: "LostReports",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemImages_LostReports_LostReportId",
                table: "ItemImages",
                column: "LostReportId",
                principalTable: "LostReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemImages_LostReports_LostReportId",
                table: "ItemImages");

            migrationBuilder.DropTable(
                name: "LostReports");

            migrationBuilder.DropIndex(
                name: "IX_ItemImages_LostReportId",
                table: "ItemImages");
        }
    }
}
