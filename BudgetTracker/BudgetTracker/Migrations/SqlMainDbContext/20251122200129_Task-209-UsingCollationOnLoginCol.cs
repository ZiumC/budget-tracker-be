using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetTracker.Migrations.SqlMainDbContext
{
    /// <inheritdoc />
    public partial class Task209UsingCollationOnLoginCol : Migration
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
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Budget", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    IsNeeds = table.Column<bool>(type: "bit", nullable: true),
                    IsWants = table.Column<bool>(type: "bit", nullable: true),
                    IsSavings = table.Column<bool>(type: "bit", nullable: true),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Login = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, collation: "SQL_Latin1_General_CP1_CS_AS"),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordSalt = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LoginAttempts = table.Column<int>(type: "int", nullable: false),
                    ChangeAttempts = table.Column<int>(type: "int", nullable: false),
                    IsEmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    IsEnabled2Fa = table.Column<bool>(type: "bit", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TotpSecret = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SuspendedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChangeSuspendedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Income",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Wage = table.Column<decimal>(type: "money", nullable: false),
                    Savings = table.Column<decimal>(type: "money", nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSurplus = table.Column<bool>(type: "bit", nullable: false),
                    ForSavings = table.Column<bool>(type: "bit", nullable: false),
                    IdBudget = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    IdBudget = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    Estimated = table.Column<decimal>(type: "money", nullable: true),
                    RealPrice = table.Column<decimal>(type: "money", nullable: true),
                    Price = table.Column<decimal>(type: "money", nullable: true),
                    Refund = table.Column<decimal>(type: "money", nullable: true),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "IncomeCategoryAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdIncome = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdCategory = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncomeCategoryAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncomeCategoryAssignments_Category_IdCategory",
                        column: x => x.IdCategory,
                        principalTable: "Category",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_IncomeCategoryAssignments_Income_IdIncome",
                        column: x => x.IdIncome,
                        principalTable: "Income",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentCategoryAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdPayment = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdCategory = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentCategoryAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentCategoryAssignments_Category_IdCategory",
                        column: x => x.IdCategory,
                        principalTable: "Category",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategoryAssignments_Payment_IdPayment",
                        column: x => x.IdPayment,
                        principalTable: "Payment",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Budget",
                columns: new[] { "Id", "DateEnd", "DateStart", "Name", "OwnerId" },
                values: new object[,]
                {
                    { new Guid("11d270ff-d7af-4c73-a333-8266bc930f2f"), new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "February", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") },
                    { new Guid("25b65146-47b7-4441-a7e6-86444a847884"), new DateTime(2025, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "March", new Guid("1fc47163-f62a-4a08-b5dd-c0709225e91a") },
                    { new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "January", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") }
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "DateUpdated", "Description", "Discriminator", "Name", "OwnerId" },
                values: new object[] { new Guid("24c9d853-ae67-47a9-abbd-4a2a177e6781"), new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "cos tam", "IncomeCategoryModel", "Oszczędności", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "DateUpdated", "Description", "Discriminator", "IsNeeds", "IsSavings", "IsWants", "Name", "OwnerId" },
                values: new object[,]
                {
                    { new Guid("2d3a97d3-71da-40a7-ade3-a318493bdc8a"), new DateTime(2024, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Np: akumulator, płyny do felg, serwis, chemikalia, wycieraczki itp.", "PaymentCategoryModel", false, false, true, "Motoryzacja", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") },
                    { new Guid("58e9abad-a47f-4720-bd11-2c2e8c029074"), new DateTime(2024, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Np: reguralne oszczędzanie, dedykowane przelewy.", "PaymentCategoryModel", false, true, false, "Oszczędzanie", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") },
                    { new Guid("62b08de2-80a2-4a26-a007-5677e7dfa169"), new DateTime(2024, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Np: prywatne wizyty u lekarza, zdrowie psychiczne/fizyczne.", "PaymentCategoryModel", true, false, false, "Zdrowie", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") },
                    { new Guid("879edba8-a5c1-425b-975e-18e852ba5688"), new DateTime(2024, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Np: jedzenie.", "PaymentCategoryModel", true, false, false, "Jedzenie", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") },
                    { new Guid("97630417-7450-45be-bcbd-a7f8ee11ec93"), new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Np: wizyty u weterynarza, operacje, leki dla zwierząt, jedzenie.", "PaymentCategoryModel", true, false, false, "Weterynarz", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") }
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "DateUpdated", "Description", "Discriminator", "Name", "OwnerId" },
                values: new object[] { new Guid("fe52f683-244f-4831-ac0c-c8e22f6a19a7"), new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "IncomeCategoryModel", "Wypłata", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17") });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "ChangeAttempts", "ChangeSuspendedDate", "Email", "IsEmailConfirmed", "IsEnabled2Fa", "Login", "LoginAttempts", "Password", "PasswordSalt", "RefreshToken", "SuspendedDate", "TotpSecret" },
                values: new object[,]
                {
                    { new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 0, null, "te1@test.pl", true, false, "Test1", 0, "5B4E949D957E607B71BAEA878554496F3F541A5287991FED468B3FEB3FC09744", "aaaa", null, null, null },
                    { new Guid("1f2e081a-7809-4edb-a56c-25ebad0f2698"), 3, null, "te13@test.pl", true, false, "Test13", 0, "D8F132ADF79B047337E3EDD939A589FE10FA990C35C222F939C5583735205CE2", "oooo", null, null, null },
                    { new Guid("1fc47163-f62a-4a08-b5dd-c0709225e91a"), 0, null, "te2@test.pl", true, false, "Test2", 0, "649B02BE2FF8E93C851D4B3644833A8B24058413DE1168A24239125EC3656AE7", "bbbb", null, null, null },
                    { new Guid("2226d242-0ec0-4aae-8f59-9bcbd3de30e0"), 0, null, "te11@test.pl", true, false, "Test11", 0, "44CC3BAB705CA7326CD8933854C496C78C636B887D279353779E29EFEC3951B3", "llll", null, null, null },
                    { new Guid("232e0cc7-3864-43e9-bb7b-ae62d7a0e65b"), 0, null, "te9@test.pl", true, false, "Test9", 0, "08B3B233AC578DC5FA9998C1E3986B0970EB0C8F3374410A376182113AF626ED", "jjjj", null, null, null },
                    { new Guid("248aa68b-c11c-4294-9891-30d9844b4070"), 0, null, "te5@test.pl", true, false, "Test5", 0, "CB99E38FAA01E6BD45B3743FD9054EB895CDAA6E3735A481F6AEC5DA06AC3D78", "eeee", null, null, null },
                    { new Guid("3afc095b-e8f1-4131-b340-6facd43e2f21"), 0, null, "Test@user112.pl", false, false, "TestUser112", 0, "test", "test", null, null, null },
                    { new Guid("4648f576-cd01-4342-ba8c-f96400769179"), 0, null, "Test114@ww.pl", true, false, "TestUser114", 0, "", "", null, null, null },
                    { new Guid("5ff677bd-94ed-4d26-aeca-2ab4ebd576e9"), 0, null, "te10@test.pl", true, false, "Test10", 0, "528E35715C9FEC9B92A35D5707BECD330FAB0354EC283C58A8A0C19B489103D8", "kkkk", null, null, null },
                    { new Guid("63c36efe-9632-4e61-a189-d242947b380d"), 0, null, "te6@test.pl", false, false, "Test6", 0, "test", "gggg", null, null, null },
                    { new Guid("717c0392-2cc1-48d4-8a4d-358599edeb67"), 0, null, "Test@user111.pl", false, false, "TestUser111", 0, "test", "test", null, null, null },
                    { new Guid("7a521951-07c7-413f-8803-972a0e11acd1"), 0, null, "te7@test.pl", true, false, "Test7", 0, "1458B1BDF085F90B0319D5561DC05FBB87252B015EEEEFD1AB46EE8D63FC47C4", "hhhh", null, null, null },
                    { new Guid("b792fd12-dafe-4aba-9d19-0b6e1327f163"), 0, null, "te8@test.pl", true, false, "Test8", 0, "190DCF1E981FED8FB0EC865ED2447EE7F318932E38C6E539115288748C8E8BCE", "iiii", null, null, null },
                    { new Guid("bd605856-83ce-4535-bc4d-14b08376dc2e"), 0, null, "te4@test.pl", true, false, "Test4", 0, "test", "dddd", null, new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { new Guid("c7cf928c-ac53-4258-854e-aab7ac879a85"), 0, null, "te3@test.pl", true, false, "Test3", 0, "C7BF980291AAD15D9AB7973A73FB23408F484A6CAD7E9ADB1951EC27ED8367B4", "ffff", null, null, null },
                    { new Guid("d6d14d5b-dec1-4a1d-bc0a-0078facc9b82"), 0, null, "te12@test.pl", true, false, "Test12", 0, "C42367128ACEC1D90517CDDD665FBC2A546755E2547E806B9D8D08BCB484BC73", "mmmm", null, null, null },
                    { new Guid("fe5b894a-b2d7-454c-9c0a-825d0f81e550"), 0, null, "Test113@ww.pl", true, false, "TestUser113", 0, "", "", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Income",
                columns: new[] { "Id", "DateUpdated", "ForSavings", "IdBudget", "IsSurplus", "Name", "OwnerId", "Savings", "Wage" },
                values: new object[,]
                {
                    { new Guid("034526ce-d933-4397-819e-dab678286a59"), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), false, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Oszczednosci", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 0.00m, 2055m },
                    { new Guid("8676499e-db07-4586-a469-f7983b527d9f"), new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), true, "Nadwyżka", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 0.00m, 121.22m },
                    { new Guid("b92de00d-e308-41b1-877a-6febabe8cf18"), new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), false, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Wypłata", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 123m, 2355m }
                });

            migrationBuilder.InsertData(
                table: "Payment",
                columns: new[] { "Id", "Comment", "DateUpdated", "Discriminator", "Estimated", "IdBudget", "IsPaid", "Name", "OwnerId", "RealPrice" },
                values: new object[,]
                {
                    { new Guid("0873b71e-9d58-4b14-94af-4e819b431031"), null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "PlannedPaymentModel", 254.01m, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Serwis motocykla", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 300.01m },
                    { new Guid("10ba844d-0cc5-4eec-9412-7a9b8b16623d"), null, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "PlannedPaymentModel", 400.00m, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), true, "Weterynarz", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 339.00m },
                    { new Guid("304e0db6-a457-47b2-b025-7c54dc31e563"), null, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "PlannedPaymentModel", 600.00m, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Lekarz", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 200.00m },
                    { new Guid("3ad072ae-2245-4531-bcee-b7a60713d607"), null, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "PlannedPaymentModel", 123.00m, new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), true, "Klawiatura", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 123.00m }
                });

            migrationBuilder.InsertData(
                table: "Payment",
                columns: new[] { "Id", "Comment", "DateUpdated", "Discriminator", "IdBudget", "IsPaid", "Name", "OwnerId", "Price", "Refund" },
                values: new object[,]
                {
                    { new Guid("a3376dca-a904-44c7-bdc5-f13b5ad3d1cb"), null, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "RegularPaymentModel", new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), true, "Jedzenie", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 210.00m, 0.00m },
                    { new Guid("b739ef8a-1b55-4f54-9ba6-0146c3bd3c2e"), null, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "RegularPaymentModel", new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Leki", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 285.22m, 56.02m },
                    { new Guid("c0d3e2cb-ed22-44b9-92d8-1b14998de4c2"), null, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "RegularPaymentModel", new Guid("704d278f-cde1-4602-824f-c609ae29da3b"), false, "Nelka", new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"), 180.00m, 95.00m }
                });

            migrationBuilder.InsertData(
                table: "IncomeCategoryAssignments",
                columns: new[] { "Id", "Comment", "DateUpdated", "IdCategory", "IdIncome" },
                values: new object[,]
                {
                    { new Guid("65ae9c8b-59c2-4192-8cb9-b0885d38ee97"), "", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("fe52f683-244f-4831-ac0c-c8e22f6a19a7"), new Guid("b92de00d-e308-41b1-877a-6febabe8cf18") },
                    { new Guid("6e24a82f-6d8a-47dc-b8bf-777ca6a1a15f"), "Savings", new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("24c9d853-ae67-47a9-abbd-4a2a177e6781"), new Guid("034526ce-d933-4397-819e-dab678286a59") }
                });

            migrationBuilder.InsertData(
                table: "PaymentCategoryAssignments",
                columns: new[] { "Id", "Comment", "DateUpdated", "IdCategory", "IdPayment" },
                values: new object[,]
                {
                    { new Guid("00038589-86f5-4a5a-9ec7-7ae2fce2d906"), "Psie puchy", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("97630417-7450-45be-bcbd-a7f8ee11ec93"), new Guid("c0d3e2cb-ed22-44b9-92d8-1b14998de4c2") },
                    { new Guid("0f761e4a-4322-41fe-90b8-b7db8f83b722"), "Serwis", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("2d3a97d3-71da-40a7-ade3-a318493bdc8a"), new Guid("0873b71e-9d58-4b14-94af-4e819b431031") },
                    { new Guid("3accf8d4-b37b-4178-b418-b424d05757c5"), "Wizyta", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("62b08de2-80a2-4a26-a007-5677e7dfa169"), new Guid("304e0db6-a457-47b2-b025-7c54dc31e563") },
                    { new Guid("4adeffbe-cf25-4318-8c61-0820a94ad25d"), "", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("879edba8-a5c1-425b-975e-18e852ba5688"), new Guid("a3376dca-a904-44c7-bdc5-f13b5ad3d1cb") },
                    { new Guid("56c2544e-a4b7-43ad-bb4b-c7b57a87a29a"), "Wizyta u psiego ortopedy", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("97630417-7450-45be-bcbd-a7f8ee11ec93"), new Guid("10ba844d-0cc5-4eec-9412-7a9b8b16623d") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Income_IdBudget",
                table: "Income",
                column: "IdBudget");

            migrationBuilder.CreateIndex(
                name: "IX_IncomeCategoryAssignments_IdCategory",
                table: "IncomeCategoryAssignments",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_IncomeCategoryAssignments_IdIncome",
                table: "IncomeCategoryAssignments",
                column: "IdIncome",
                unique: true,
                filter: "[IdIncome] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_IdBudget",
                table: "Payment",
                column: "IdBudget");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategoryAssignments_IdCategory",
                table: "PaymentCategoryAssignments",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategoryAssignments_IdPayment",
                table: "PaymentCategoryAssignments",
                column: "IdPayment",
                unique: true,
                filter: "[IdPayment] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_Login",
                table: "User",
                column: "Login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncomeCategoryAssignments");

            migrationBuilder.DropTable(
                name: "PaymentCategoryAssignments");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Income");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "Budget");
        }
    }
}
