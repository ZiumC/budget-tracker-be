using BudgetTracker.Models.DatabaseModels;

namespace BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed
{
    public class PlannedPaymentSeed
    {
        public enum Type { HEALTH, APARTMENT_FEE, TUITION }
        public readonly List<PlannedPayment> PlannedPayments = new List<PlannedPayment>();

        public PlannedPaymentSeed()
        {
            PlannedPayments.Add(new PlannedPayment
            {
                Id = SeedStaticValues.PlannedPaymentsGuid.GetValueOrDefault(Type.HEALTH),
                Name = "Luxmed",
                Estimated = 312.00m,
                RealPrice = 0.00m,
                IsPaid = false,
                Comment = "string",
                DateUpdated = DateTime.Parse("02/01/2024"),
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });

            PlannedPayments.Add(new PlannedPayment
            {
                Id = SeedStaticValues.PlannedPaymentsGuid.GetValueOrDefault(Type.APARTMENT_FEE),
                Name = "Spółdzielnia mieszkaniowa",
                Estimated = 901.00m,
                RealPrice = 801.00m,
                IsPaid = true,
                DateUpdated = DateTime.Parse("01/01/2024"),
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });

            PlannedPayments.Add(new PlannedPayment
            {
                Id = SeedStaticValues.PlannedPaymentsGuid.GetValueOrDefault(Type.TUITION),
                Name = "Studia",
                Estimated = 1451.22m,
                RealPrice = 0.00m,
                IsPaid = true,
                DateUpdated = DateTime.Parse("03/01/2024"),
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });
        }
    }
}
