using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TVShop.Migrations
{
    /// <inheritdoc />
    public partial class ikkijjdncj_85 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Televisions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 22, 8, 35, 13, 86, DateTimeKind.Local).AddTicks(9863));

            migrationBuilder.UpdateData(
                table: "Televisions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 22, 8, 35, 13, 86, DateTimeKind.Local).AddTicks(9870));

            migrationBuilder.UpdateData(
                table: "Televisions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 22, 8, 35, 13, 86, DateTimeKind.Local).AddTicks(9875));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 22, 8, 35, 13, 86, DateTimeKind.Local).AddTicks(9037), "$2a$11$HM2MVzfLe1oBLeL1bp.h0OGPyrqCsZ5r8mGCUNy42EiPzkhku9Zfe" });

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_CreatedAt",
                table: "ContactMessages",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_Email",
                table: "ContactMessages",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_IsRead",
                table: "ContactMessages",
                column: "IsRead");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.UpdateData(
                table: "Televisions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 2, 11, 31, 30, 421, DateTimeKind.Local).AddTicks(9835));

            migrationBuilder.UpdateData(
                table: "Televisions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 2, 11, 31, 30, 421, DateTimeKind.Local).AddTicks(9839));

            migrationBuilder.UpdateData(
                table: "Televisions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 2, 11, 31, 30, 421, DateTimeKind.Local).AddTicks(9844));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 2, 11, 31, 30, 421, DateTimeKind.Local).AddTicks(9258), "$2a$11$hfxWobeqwr71AvvfvUXXrurY1gKxUmAn57kLC3/2eOaV95mBeYU4u" });
        }
    }
}
