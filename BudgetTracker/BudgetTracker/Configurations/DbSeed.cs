namespace BudgetTracker.Configurations
{
    public static class DbSeed
    {
        public static UserSeed User = new UserSeed();
        public static BudgetSeed Budget = new BudgetSeed();
        public static PlannedPaymentSeed PlannedPayment = new PlannedPaymentSeed();
        public static PaymentSeed Payment = new PaymentSeed();
        public static BudgetDatesSeed BudgetDate = new BudgetDatesSeed();
        public static PaymentCategorySeed PaymentCategory = new PaymentCategorySeed();
        public static PaymentCategoryAssignmentSeed PaymentCategoryAssignment = new PaymentCategoryAssignmentSeed();
        public static IncomeSeed Income = new IncomeSeed();
        public static IncomeCategorySeed IncomeCategory = new IncomeCategorySeed();
        public static IncomeCategoryAssignmentSeed IncomeCategoryAssignment = new IncomeCategoryAssignmentSeed();

        public class UserSeed
        {
            public Guid User1 = new Guid("0fe57977-39df-466a-b38d-2cff7708dc17");
            public Guid User2 = new Guid("1fc47163-f62a-4a08-b5dd-c0709225e91a");
            public Guid User3 = new Guid("c7cf928c-ac53-4258-854e-aab7ac879a85");
            public Guid User4 = new Guid("bd605856-83ce-4535-bc4d-14b08376dc2e");
        }

        public class BudgetSeed
        {
            public Guid Jan = new Guid("704d278f-cde1-4602-824f-c609ae29da3b");
            public Guid Feb = new Guid("11d270ff-d7af-4c73-a333-8266bc930f2f");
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
            public DateTime JanStartDate = DateTime.Parse("01/01/2025");
            public DateTime JanEndDate = DateTime.Parse("31/01/2025");
            public DateTime FebStartDate = DateTime.Parse("01/02/2025");
            public DateTime FebEndDate = DateTime.Parse("28/02/2025");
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
