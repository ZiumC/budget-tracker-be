using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetTracker.Migrations.SqlAuthDbContext
{
    /// <inheritdoc />
    public partial class Task197AlteredTableChallangePasswordModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlackListToken",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    AccessToken = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlackListToken", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChallangeEmail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpiriationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LockDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Login = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NewEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ChallangeCode = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallangeEmail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChallangePassword",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpiriationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LockDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Login = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordSalt = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HashedPassword = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ChallangePassword = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallangePassword", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ChallangeEmail",
                columns: new[] { "Id", "ChallangeCode", "Email", "ExpiriationDate", "LockDate", "Login", "NewEmail" },
                values: new object[,]
                {
                    { new Guid("3afc095b-e8f1-4131-b340-6facd43e2f21"), "000000002", "Test@user112.pl", new DateTime(2024, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "TestUser112", null },
                    { new Guid("717c0392-2cc1-48d4-8a4d-358599edeb67"), "000000001", "Test@user111.pl", new DateTime(2030, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "TestUser111", null }
                });

            migrationBuilder.InsertData(
                table: "ChallangePassword",
                columns: new[] { "Id", "ChallangePassword", "Email", "ExpiriationDate", "HashedPassword", "LockDate", "Login", "PasswordSalt" },
                values: new object[,]
                {
                    { new Guid("4648f576-cd01-4342-ba8c-f96400769179"), "AGtFgfGfuorTafG", "Test114@ww.pl", new DateTime(2024, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "F284F057D3EA9F56030C00EDF8F608D804DA585C83180766A9E40081C0A8DB4E", new DateTime(2024, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "TestUser114", "aaaa" },
                    { new Guid("fe5b894a-b2d7-454c-9c0a-825d0f81e550"), "AGtFppGfuorTafQ", "Test113@ww.pl", new DateTime(2030, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "3909A3DA7323639383A06D8D4021E706BEC9E14AE72CABE7C65019B1CB95CF2A", new DateTime(2030, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "TestUser113", "bbbb" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChallangeEmail_Email",
                table: "ChallangeEmail",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChallangePassword_Email",
                table: "ChallangePassword",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlackListToken");

            migrationBuilder.DropTable(
                name: "ChallangeEmail");

            migrationBuilder.DropTable(
                name: "ChallangePassword");
        }
    }
}
