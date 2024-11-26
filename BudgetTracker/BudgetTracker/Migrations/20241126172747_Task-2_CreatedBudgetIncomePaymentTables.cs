using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetTracker.Migrations
{
    /// <inheritdoc />
    public partial class Task2_CreatedBudgetIncomePaymentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Budget",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DateStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Budget", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Income",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Wage = table.Column<decimal>(type: "money", nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSurplus = table.Column<bool>(type: "bit", nullable: false),
                    IdBudget = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Income", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Income_Budget_IdBudget",
                        column: x => x.IdBudget,
                        principalTable: "Budget",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "money", nullable: false),
                    Refund = table.Column<decimal>(type: "money", nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    IdBudget = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payment_Budget_IdBudget",
                        column: x => x.IdBudget,
                        principalTable: "Budget",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Budget",
                columns: new[] { "Id", "DateEnd", "DateStart", "Name" },
                values: new object[] { new Guid("7d9a5bb9-afa0-4cf5-adad-8b03c831d130"), new DateTime(2024, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Styczeń" });

            migrationBuilder.InsertData(
                table: "Income",
                columns: new[] { "Id", "DateUpdated", "IdBudget", "IsSurplus", "Name", "Wage" },
                values: new object[,]
                {
                    { new Guid("694815e3-b69d-4f59-bc64-da3fffdf777a"), new DateTime(2023, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7d9a5bb9-afa0-4cf5-adad-8b03c831d130"), true, "Nadwyżka", 121.22m },
                    { new Guid("8a946f24-7502-487b-bed3-bc07a78de2ba"), new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7d9a5bb9-afa0-4cf5-adad-8b03c831d130"), false, "Oszczednosci", 2055m },
                    { new Guid("da4e32cc-3664-4b10-9f33-dd303598f1ef"), new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7d9a5bb9-afa0-4cf5-adad-8b03c831d130"), false, "Wypłata", 2355m }
                });

            migrationBuilder.InsertData(
                table: "Payment",
                columns: new[] { "Id", "Comment", "DateUpdated", "IdBudget", "IsPaid", "Name", "Price", "Refund" },
                values: new object[,]
                {
                    { new Guid("62d48715-ce12-400f-913f-af0bc9bc4d3d"), null, new DateTime(2024, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7d9a5bb9-afa0-4cf5-adad-8b03c831d130"), true, "Jedzenie", 210.00m, 0.00m },
                    { new Guid("c2cf0be6-1403-4131-9d87-dea0c23db741"), null, new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7d9a5bb9-afa0-4cf5-adad-8b03c831d130"), false, "Nelka", 180.00m, 95.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Income_IdBudget",
                table: "Income",
                column: "IdBudget");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_IdBudget",
                table: "Payment",
                column: "IdBudget");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Income");

            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "Budget");
        }
    }
}
