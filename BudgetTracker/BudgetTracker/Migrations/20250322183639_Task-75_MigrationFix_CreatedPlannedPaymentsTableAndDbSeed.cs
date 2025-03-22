using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetTracker.Migrations
{
    /// <inheritdoc />
    public partial class Task75_MigrationFix_CreatedPlannedPaymentsTableAndDbSeed : Migration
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
                values: new object[,]
                {
                    { new Guid("11d270ff-d7af-4c73-a333-8266bc930f2f"), new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "February" },
                    { new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "January" }
                });

            migrationBuilder.InsertData(
                table: "Income",
                columns: new[] { "Id", "DateUpdated", "IdBudget", "IsSurplus", "Name", "Wage" },
                values: new object[,]
                {
                    { new Guid("034526ce-d933-4397-819e-dab678286a59"), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Oszczednosci", 2055m },
                    { new Guid("8676499e-db07-4586-a469-f7983b527d9f"), new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), true, "Nadwyżka", 121.22m },
                    { new Guid("b92de00d-e308-41b1-877a-6febabe8cf18"), new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Wypłata", 2355m }
                });

            migrationBuilder.InsertData(
                table: "Payment",
                columns: new[] { "Id", "Comment", "DateUpdated", "IdBudget", "IsPaid", "Name", "Price", "Refund" },
                values: new object[,]
                {
                    { new Guid("a3376dca-a904-44c7-bdc5-f13b5ad3d1cb"), null, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), true, "Jedzenie", 210.00m, 0.00m },
                    { new Guid("c0d3e2cb-ed22-44b9-92d8-1b14998de4c2"), null, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Nelka", 180.00m, 95.00m }
                });

            migrationBuilder.InsertData(
                table: "PlannedPayment",
                columns: new[] { "Id", "Comment", "DateUpdated", "Estimated", "IdBudget", "IsPaid", "Name", "RealPrice" },
                values: new object[,]
                {
                    { new Guid("0873b71e-9d58-4b14-94af-4e819b431031"), null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 254.01m, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Serwis motocykla", 300.01m },
                    { new Guid("10ba844d-0cc5-4eec-9412-7a9b8b16623d"), null, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 400.00m, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), true, "Weterynarz", 339.00m },
                    { new Guid("304e0db6-a457-47b2-b025-7c54dc31e563"), null, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 600.00m, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Lekarz", 200.00m }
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
                table: "Budget",
                keyColumn: "Id",
                keyValue: new Guid("11d270ff-d7af-4c73-a333-8266bc930f2f"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("034526ce-d933-4397-819e-dab678286a59"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("8676499e-db07-4586-a469-f7983b527d9f"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("b92de00d-e308-41b1-877a-6febabe8cf18"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("a3376dca-a904-44c7-bdc5-f13b5ad3d1cb"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("c0d3e2cb-ed22-44b9-92d8-1b14998de4c2"));

            migrationBuilder.DeleteData(
                table: "Budget",
                keyColumn: "Id",
                keyValue: new Guid("704d278f-cde1-4602-824f-c609ae29da3b"));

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
