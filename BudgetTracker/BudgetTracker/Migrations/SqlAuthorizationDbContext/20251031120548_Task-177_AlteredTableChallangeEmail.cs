using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetTracker.Migrations.SqlAuthorizationDbContext
{
    /// <inheritdoc />
    public partial class Task177_AlteredTableChallangeEmail : Migration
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
                    Login = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ChallangeCode = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallangeEmail", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ChallangeEmail",
                columns: new[] { "Id", "ChallangeCode", "Email", "ExpiriationDate", "Login" },
                values: new object[,]
                {
                    { new Guid("3afc095b-e8f1-4131-b340-6facd43e2f21"), "000000002", "Test@user112.pl", new DateTime(2024, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "TestUser112" },
                    { new Guid("717c0392-2cc1-48d4-8a4d-358599edeb67"), "000000001", "Test@user111.pl", new DateTime(2030, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "TestUser111" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlackListToken");

            migrationBuilder.DropTable(
                name: "ChallangeEmail");
        }
    }
}
