namespace BudgetTracker.Configurations
{
    public static class DbSeed
    {
        public static BudgetSeed Budget = new BudgetSeed();
        public static PlannedPaymentSeed PlannedPayment = new PlannedPaymentSeed();
        public static PaymentSeed Payment = new PaymentSeed();
        public static IncomeSeed Income = new IncomeSeed();
        public static BudgetDatesSeed BudgetDate = new BudgetDatesSeed();

        public class BudgetSeed
        {
            public Guid JanGuid = new Guid("704d278f-cde1-4602-824f-c609ae29da3b");
            public Guid FebGuid = new Guid("11d270ff-d7af-4c73-a333-8266bc930f2f");
        }

        public class PlannedPaymentSeed
        {
            public Guid MotobikeGuid = new Guid("0873b71e-9d58-4b14-94af-4e819b431031");
            public Guid HealtGuid = new Guid("304e0db6-a457-47b2-b025-7c54dc31e563");
            public Guid VetGuid = new Guid("10ba844d-0cc5-4eec-9412-7a9b8b16623d");
        }

        public class PaymentSeed
        {
            public Guid DogGuid = new Guid("c0d3e2cb-ed22-44b9-92d8-1b14998de4c2");
            public Guid FoodGuid = new Guid("a3376dca-a904-44c7-bdc5-f13b5ad3d1cb");
        }

        public class IncomeSeed
        {
            public Guid SurplusGuid = new Guid("8676499e-db07-4586-a469-f7983b527d9f");
            public Guid PaycheckGuid = new Guid("b92de00d-e308-41b1-877a-6febabe8cf18");
            public Guid SavingsGuid = new Guid("034526ce-d933-4397-819e-dab678286a59");
        }

        public class BudgetDatesSeed
        {
            public DateTime JanStartDate = DateTime.Parse("01/01/2025");
            public DateTime JanEndDate = DateTime.Parse("31/01/2025");
            public DateTime FebStartDate = DateTime.Parse("01/02/2025");
            public DateTime FebEndDate = DateTime.Parse("28/02/2025");
        }
    }
}
