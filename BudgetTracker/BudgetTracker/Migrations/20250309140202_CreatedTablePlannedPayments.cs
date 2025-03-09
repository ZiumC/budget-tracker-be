using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetTracker.Migrations
{
    /// <inheritdoc />
    public partial class CreatedTablePlannedPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("694815e3-b69d-4f59-bc64-da3fffdf777a"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("8a946f24-7502-487b-bed3-bc07a78de2ba"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("da4e32cc-3664-4b10-9f33-dd303598f1ef"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("62d48715-ce12-400f-913f-af0bc9bc4d3d"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("c2cf0be6-1403-4131-9d87-dea0c23db741"));

            migrationBuilder.DeleteData(
                table: "Budget",
                keyColumn: "Id",
                keyValue: new Guid("7d9a5bb9-afa0-4cf5-adad-8b03c831d130"));

            migrationBuilder.CreateTable(
                name: "PlannedPayment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Estimated = table.Column<decimal>(type: "money", nullable: false),
                    RealPrice = table.Column<decimal>(type: "money", nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    IdBudget = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedPayment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlannedPayment_Budget_IdBudget",
                        column: x => x.IdBudget,
                        principalTable: "Budget",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Budget",
                columns: new[] { "Id", "DateEnd", "DateStart", "Name" },
                values: new object[] { new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Styczeń" });

            migrationBuilder.InsertData(
                table: "Income",
                columns: new[] { "Id", "DateUpdated", "IdBudget", "IsSurplus", "Name", "Wage" },
                values: new object[,]
                {
                    { new Guid("0d4a2a12-c314-445d-83cb-81ab6817ea52"), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), false, "Wypłata", 2355m },
                    { new Guid("27b4f672-ba97-4037-8671-0498dea1f6d8"), new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), true, "Nadwyżka", 121.22m },
                    { new Guid("a05c4a33-6e07-432a-b1a1-70af3c8d422b"), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), false, "Oszczednosci", 2055m }
                });

            migrationBuilder.InsertData(
                table: "Payment",
                columns: new[] { "Id", "Comment", "DateUpdated", "IdBudget", "IsPaid", "Name", "Price", "Refund" },
                values: new object[,]
                {
                    { new Guid("01d49cbf-d3de-422a-bcde-cf19d88663e8"), null, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), true, "Jedzenie", 210.00m, 0.00m },
                    { new Guid("f9b9fe1e-937a-41a6-bfa7-ba60e0f98a9f"), null, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), false, "Nelka", 180.00m, 95.00m }
                });

            migrationBuilder.InsertData(
                table: "PlannedPayment",
                columns: new[] { "Id", "Comment", "DateUpdated", "Estimated", "IdBudget", "IsPaid", "Name", "RealPrice" },
                values: new object[,]
                {
                    { new Guid("35ab3325-5623-409e-9128-e409a02eb821"), null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 254.01m, new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), false, "Serwis motocykla", 300.01m },
                    { new Guid("be08f653-bbfc-46b6-9da9-8916dd997474"), null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 600.00m, new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), false, "Lekarz", 200.00m },
                    { new Guid("dd64e0cc-9660-41a2-b55f-26ad0daa3ce5"), null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 400.00m, new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"), true, "Weterynarz", 339.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlannedPayment_IdBudget",
                table: "PlannedPayment",
                column: "IdBudget");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlannedPayment");

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("0d4a2a12-c314-445d-83cb-81ab6817ea52"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("27b4f672-ba97-4037-8671-0498dea1f6d8"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("a05c4a33-6e07-432a-b1a1-70af3c8d422b"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("01d49cbf-d3de-422a-bcde-cf19d88663e8"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("f9b9fe1e-937a-41a6-bfa7-ba60e0f98a9f"));

            migrationBuilder.DeleteData(
                table: "Budget",
                keyColumn: "Id",
                keyValue: new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"));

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
        }
    }
}
