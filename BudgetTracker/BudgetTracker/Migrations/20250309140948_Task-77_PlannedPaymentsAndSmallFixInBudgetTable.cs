using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetTracker.Migrations
{
    /// <inheritdoc />
    public partial class Task77_PlannedPaymentsAndSmallFixInBudgetTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                table: "PlannedPayment",
                keyColumn: "Id",
                keyValue: new Guid("35ab3325-5623-409e-9128-e409a02eb821"));

            migrationBuilder.DeleteData(
                table: "PlannedPayment",
                keyColumn: "Id",
                keyValue: new Guid("be08f653-bbfc-46b6-9da9-8916dd997474"));

            migrationBuilder.DeleteData(
                table: "PlannedPayment",
                keyColumn: "Id",
                keyValue: new Guid("dd64e0cc-9660-41a2-b55f-26ad0daa3ce5"));

            migrationBuilder.DeleteData(
                table: "Budget",
                keyColumn: "Id",
                keyValue: new Guid("f1a3c3d9-fde5-40fe-8662-3bb651795003"));

            migrationBuilder.InsertData(
                table: "Budget",
                columns: new[] { "Id", "DateEnd", "DateStart", "Name" },
                values: new object[] { new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Styczeń" });

            migrationBuilder.InsertData(
                table: "Income",
                columns: new[] { "Id", "DateUpdated", "IdBudget", "IsSurplus", "Name", "Wage" },
                values: new object[,]
                {
                    { new Guid("24be25bf-0c18-461e-a8a1-6318c8cdfb3e"), new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), true, "Nadwyżka", 121.22m },
                    { new Guid("ca3f548e-a082-4053-8dc3-6612cee87c15"), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), false, "Oszczednosci", 2055m },
                    { new Guid("da374f8f-3023-42c1-a436-ed7db0431590"), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), false, "Wypłata", 2355m }
                });

            migrationBuilder.InsertData(
                table: "Payment",
                columns: new[] { "Id", "Comment", "DateUpdated", "IdBudget", "IsPaid", "Name", "Price", "Refund" },
                values: new object[,]
                {
                    { new Guid("03b5add0-91f6-468d-912c-8cc3786ad57d"), null, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), true, "Jedzenie", 210.00m, 0.00m },
                    { new Guid("e37bb308-83f4-4cfc-993f-6803c320b6de"), null, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), false, "Nelka", 180.00m, 95.00m }
                });

            migrationBuilder.InsertData(
                table: "PlannedPayment",
                columns: new[] { "Id", "Comment", "DateUpdated", "Estimated", "IdBudget", "IsPaid", "Name", "RealPrice" },
                values: new object[,]
                {
                    { new Guid("162de2c0-3517-4187-8e8f-164d74ca65e4"), null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 254.01m, new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), false, "Serwis motocykla", 300.01m },
                    { new Guid("3c77f9c2-4241-473e-9b07-8a83fdeceb9f"), null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 400.00m, new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), true, "Weterynarz", 339.00m },
                    { new Guid("78a396dc-37dc-4101-a7e3-bf252b18cf8e"), null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 600.00m, new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"), false, "Lekarz", 200.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("24be25bf-0c18-461e-a8a1-6318c8cdfb3e"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("ca3f548e-a082-4053-8dc3-6612cee87c15"));

            migrationBuilder.DeleteData(
                table: "Income",
                keyColumn: "Id",
                keyValue: new Guid("da374f8f-3023-42c1-a436-ed7db0431590"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("03b5add0-91f6-468d-912c-8cc3786ad57d"));

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "Id",
                keyValue: new Guid("e37bb308-83f4-4cfc-993f-6803c320b6de"));

            migrationBuilder.DeleteData(
                table: "PlannedPayment",
                keyColumn: "Id",
                keyValue: new Guid("162de2c0-3517-4187-8e8f-164d74ca65e4"));

            migrationBuilder.DeleteData(
                table: "PlannedPayment",
                keyColumn: "Id",
                keyValue: new Guid("3c77f9c2-4241-473e-9b07-8a83fdeceb9f"));

            migrationBuilder.DeleteData(
                table: "PlannedPayment",
                keyColumn: "Id",
                keyValue: new Guid("78a396dc-37dc-4101-a7e3-bf252b18cf8e"));

            migrationBuilder.DeleteData(
                table: "Budget",
                keyColumn: "Id",
                keyValue: new Guid("326778f2-f4a9-4a3d-9e63-a30b0a5aba69"));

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
        }
    }
}
