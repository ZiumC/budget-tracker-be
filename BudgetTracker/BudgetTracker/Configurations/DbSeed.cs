namespace BudgetTracker.Configurations
{
    public static class DbSeed
    {
        public static UserSeed User = new UserSeed();
        public static ChallangeEmailSeed ChallangeEmail = new ChallangeEmailSeed();
        public static ChallangePasswordSeed ChallangePassword = new ChallangePasswordSeed();
        public static BudgetSeed Budget = new BudgetSeed();
        public static PlannedPaymentSeed PlannedPayment = new PlannedPaymentSeed();
        public static PaymentSeed Payment = new PaymentSeed();
        public static BudgetDatesSeed BudgetDate = new BudgetDatesSeed();
        public static PaymentCategorySeed PaymentCategory = new PaymentCategorySeed();
        public static PaymentCategoryAssignmentSeed PaymentCategoryAssignment = new PaymentCategoryAssignmentSeed();
        public static IncomeSeed Income = new IncomeSeed();
        public static IncomeCategorySeed IncomeCategory = new IncomeCategorySeed();
        public static IncomeCategoryAssignmentSeed IncomeCategoryAssignment = new IncomeCategoryAssignmentSeed();
        public const string MockCode = "000111222";
        public const string MockPassword = "000000000000000";
        public class ChallangePasswordSeed
        {
            //public ChallangePass NotExpired = new ChallangePass
            //{
            //    Id = new Guid("fe5b894a-b2d7-454c-9c0a-825d0f81e550"),
            //    ExpiriationDate = DateTime.Parse("31/10/2030"),
            //    LockDate = DateTime.Parse("30/10/2030"),
            //    Login = "TestUser113",
            //    Email = "Test113@ww.pl",
            //    ChallangePassword = "AGtFppGfuorTafQ",
            //    PasswordSalt = "bbbb",
            //    HashedPassword = "3909A3DA7323639383A06D8D4021E706BEC9E14AE72CABE7C65019B1CB95CF2A"

            //};

            //public ChallangePass Expired = new ChallangePass
            //{
            //    Id = new Guid("4648f576-cd01-4342-ba8c-f96400769179"),
            //    ExpiriationDate = DateTime.Parse("31/10/2024"),
            //    LockDate = DateTime.Parse("31/10/2024"),
            //    Login = "TestUser114",
            //    Email = "Test114@ww.pl",
            //    ChallangePassword = "AGtFgfGfuorTafG",
            //    PasswordSalt = "aaaa",
            //    HashedPassword = "F284F057D3EA9F56030C00EDF8F608D804DA585C83180766A9E40081C0A8DB4E"
            //};

            public class ChallangePass
            {
                public Guid Id { get; set; }
                public DateTime ExpiriationDate { get; set; }
                public DateTime LockDate { get; set; }
                public required string PasswordSalt { get; set; }
                public required string HashedPassword { get; set; }
                public required string Login { get; set; }
                public required string Email { get; set; }
                public required string ChallangePassword { get; set; }
            }
        }
        public class ChallangeEmailSeed
        {
            //public ChallangeEmail NotExpired = new ChallangeEmail
            //{
            //    Id = new Guid("717c0392-2cc1-48d4-8a4d-358599edeb67"),
            //    ExpiriationDate = DateTime.Parse("31/10/2030"),
            //    LockDate = DateTime.Parse("31/10/2024"),
            //    Login = "TestUser111",
            //    Email = "Test@user111.pl",
            //    ChallangeCode = "000000001"
            //};

            //public ChallangeEmail Expired = new ChallangeEmail
            //{
            //    Id = new Guid("3afc095b-e8f1-4131-b340-6facd43e2f21"),
            //    ExpiriationDate = DateTime.Parse("31/10/2024"),
            //    LockDate = DateTime.Parse("31/10/2024"),
            //    Login = "TestUser112",
            //    Email = "Test@user112.pl",
            //    ChallangeCode = "000000002"
            //};

            public class ChallangeEmail
            {
                public Guid Id { get; set; }
                public DateTime ExpiriationDate { get; set; }
                public DateTime LockDate { get; set; }
                public required string Login { get; set; }
                public required string Email { get; set; }
                public required string ChallangeCode { get; set; }
            }
        }

        public class UserSeed
        {
            //public User User1 = new User
            //{
            //    Id = new Guid("0fe57977-39df-466a-b38d-2cff7708dc17"),
            //    Login = "Test1",
            //    Email = "te1@test.pl",
            //    PasswordHash = "5B4E949D957E607B71BAEA878554496F3F541A5287991FED468B3FEB3FC09744",
            //    Password = "test",
            //    Salt = "aaaa"
            //};
            //public User User2 = new User
            //{
            //    Id = new Guid("1fc47163-f62a-4a08-b5dd-c0709225e91a"),
            //    Login = "Test2",
            //    Email = "te2@test.pl",
            //    PasswordHash = "649B02BE2FF8E93C851D4B3644833A8B24058413DE1168A24239125EC3656AE7",
            //    Password = "test",
            //    Salt = "bbbb"
            //};
            //public User User3 = new User
            //{
            //    Id = new Guid("c7cf928c-ac53-4258-854e-aab7ac879a85"),
            //    Login = "Test3",
            //    Email = "te3@test.pl",
            //    PasswordHash = "C7BF980291AAD15D9AB7973A73FB23408F484A6CAD7E9ADB1951EC27ED8367B4",
            //    Password = "test",
            //    Salt = "ffff"
            //};
            //public User User4 = new User
            //{
            //    Id = new Guid("bd605856-83ce-4535-bc4d-14b08376dc2e"),
            //    Login = "Test4",
            //    Email = "te4@test.pl",
            //    PasswordHash = "test",
            //    Password = "test",
            //    Salt = "dddd"
            //};
            //public User User5 = new User
            //{
            //    Id = new Guid("248aa68b-c11c-4294-9891-30d9844b4070"),
            //    Login = "Test5",
            //    Email = "te5@test.pl",
            //    PasswordHash = "CB99E38FAA01E6BD45B3743FD9054EB895CDAA6E3735A481F6AEC5DA06AC3D78",
            //    Password = "test",
            //    Salt = "eeee"
            //};
            //public User User6 = new User
            //{
            //    Id = new Guid("63c36efe-9632-4e61-a189-d242947b380d"),
            //    Login = "Test6",
            //    Email = "te6@test.pl",
            //    PasswordHash = "test",
            //    Password = "test",
            //    Salt = "gggg"
            //};
            //public User User7 = new User
            //{
            //    Id = new Guid("7a521951-07c7-413f-8803-972a0e11acd1"),
            //    Login = "Test7",
            //    Email = "te7@test.pl",
            //    PasswordHash = "1458B1BDF085F90B0319D5561DC05FBB87252B015EEEEFD1AB46EE8D63FC47C4",
            //    Password = "test",
            //    Salt = "hhhh"
            //};
            //public User User8 = new User
            //{
            //    Id = new Guid("b792fd12-dafe-4aba-9d19-0b6e1327f163"),
            //    Login = "Test8",
            //    Email = "te8@test.pl",
            //    PasswordHash = "190DCF1E981FED8FB0EC865ED2447EE7F318932E38C6E539115288748C8E8BCE",
            //    Password = "test",
            //    Salt = "iiii"
            //};
            //public User User9 = new User
            //{
            //    Id = new Guid("232e0cc7-3864-43e9-bb7b-ae62d7a0e65b"),
            //    Login = "Test9",
            //    Email = "te9@test.pl",
            //    PasswordHash = "08B3B233AC578DC5FA9998C1E3986B0970EB0C8F3374410A376182113AF626ED",
            //    Password = "test",
            //    Salt = "jjjj"
            //};
            //public User User10 = new User
            //{
            //    Id = new Guid("5ff677bd-94ed-4d26-aeca-2ab4ebd576e9"),
            //    Login = "Test10",
            //    Email = "te10@test.pl",
            //    PasswordHash = "528E35715C9FEC9B92A35D5707BECD330FAB0354EC283C58A8A0C19B489103D8",
            //    Password = "test",
            //    Salt = "kkkk"
            //};
            //public User User11 = new User
            //{
            //    Id = new Guid("2226d242-0ec0-4aae-8f59-9bcbd3de30e0"),
            //    Login = "Test11",
            //    Email = "te11@test.pl",
            //    PasswordHash = "44CC3BAB705CA7326CD8933854C496C78C636B887D279353779E29EFEC3951B3",
            //    Password = "test",
            //    Salt = "llll"
            //};
            //public User User12 = new User
            //{
            //    Id = new Guid("d6d14d5b-dec1-4a1d-bc0a-0078facc9b82"),
            //    Login = "Test12",
            //    Email = "te12@test.pl",
            //    PasswordHash = "C42367128ACEC1D90517CDDD665FBC2A546755E2547E806B9D8D08BCB484BC73",
            //    Password = "test",
            //    Salt = "mmmm"
            //};
            //public User User13 = new User
            //{
            //    Id = new Guid("1f2e081a-7809-4edb-a56c-25ebad0f2698"),
            //    Login = "Test13",
            //    Email = "te13@test.pl",
            //    PasswordHash = "D8F132ADF79B047337E3EDD939A589FE10FA990C35C222F939C5583735205CE2",
            //    Password = "test",
            //    Salt = "oooo"
            //};

            public class User
            {
                public Guid Id { get; set; }
                public required string Login { get; set; }
                public required string Password { get; set; }
                public required string PasswordHash { get; set; }
                public required string Email { get; set; }
                public required string Salt { get; set; }
            }
        }

        public class BudgetSeed
        {
            public Guid Jan = new Guid("704d278f-cde1-4602-824f-c609ae29da3b");
            public Guid Feb = new Guid("11d270ff-d7af-4c73-a333-8266bc930f2f");
            public Guid Mar = new Guid("25b65146-47b7-4441-a7e6-86444a847884");
        }

        public class PlannedPaymentSeed
        {
            public Guid Motobike = new Guid("0873b71e-9d58-4b14-94af-4e819b431031");
            public Guid Health = new Guid("304e0db6-a457-47b2-b025-7c54dc31e563");
            public Guid Vet = new Guid("10ba844d-0cc5-4eec-9412-7a9b8b16623d");
            public Guid Electronic = new Guid("3ad072ae-2245-4531-bcee-b7a60713d607");
        }

        public class PaymentSeed
        {
            public Guid DogsFood = new Guid("c0d3e2cb-ed22-44b9-92d8-1b14998de4c2");
            public Guid Food = new Guid("a3376dca-a904-44c7-bdc5-f13b5ad3d1cb");
            public Guid Pills = new Guid("b739ef8a-1b55-4f54-9ba6-0146c3bd3c2e");
        }

        public class IncomeSeed
        {
            public Guid Surplus = new Guid("8676499e-db07-4586-a469-f7983b527d9f");
            public Guid Paycheck = new Guid("b92de00d-e308-41b1-877a-6febabe8cf18");
            public Guid Savings = new Guid("034526ce-d933-4397-819e-dab678286a59");
        }

        public class IncomeCategorySeed
        {
            public Guid Savings = new Guid("24c9d853-ae67-47a9-abbd-4a2a177e6781");
            public Guid Paycheck = new Guid("fe52f683-244f-4831-ac0c-c8e22f6a19a7");
        }

        public class IncomeCategoryAssignmentSeed
        {
            public Guid Surplus = new Guid("6e24a82f-6d8a-47dc-b8bf-777ca6a1a15f");
            public Guid Paycheck = new Guid("65ae9c8b-59c2-4192-8cb9-b0885d38ee97");
        }

        public class BudgetDatesSeed
        {
            //public DateTime JanStartDate = DateTime.Parse("01/01/2025");
            //public DateTime JanEndDate = DateTime.Parse("31/01/2025");
            //public DateTime FebStartDate = DateTime.Parse("01/02/2025");
            //public DateTime FebEndDate = DateTime.Parse("28/02/2025");
            //public DateTime MarStartDate = DateTime.Parse("01/03/2025");
            //public DateTime MarEndDate = DateTime.Parse("31/03/2025");
        }

        public class PaymentCategorySeed
        {
            public Guid Motorization = new Guid("2d3a97d3-71da-40a7-ade3-a318493bdc8a");
            public Guid Health = new Guid("62b08de2-80a2-4a26-a007-5677e7dfa169");
            public Guid Vet = new Guid("97630417-7450-45be-bcbd-a7f8ee11ec93");
            public Guid Food = new Guid("879edba8-a5c1-425b-975e-18e852ba5688");
            public Guid Savings = new Guid("58e9abad-a47f-4720-bd11-2c2e8c029074");
        }

        public class PaymentCategoryAssignmentSeed
        {
            public Guid Motorization = new Guid("0f761e4a-4322-41fe-90b8-b7db8f83b722");
            public Guid Health = new Guid("3accf8d4-b37b-4178-b418-b424d05757c5");
            public Guid Vet = new Guid("56c2544e-a4b7-43ad-bb4b-c7b57a87a29a");
            public Guid DogsFood = new Guid("00038589-86f5-4a5a-9ec7-7ae2fce2d906");
            public Guid Food = new Guid("4adeffbe-cf25-4318-8c61-0820a94ad25d");
        }
    }
}
