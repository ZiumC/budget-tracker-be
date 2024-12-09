using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Tests.Utils.Seed
{
    public class BudgetSeed
    {
        public enum Month { JAN, FEB }
        public readonly List<Budget> Budgets = new List<Budget>();

        public BudgetSeed()
        {
            Budgets.Add(new Budget
            {
                Id = SeedStaticValues.BudgetsGuid.GetValueOrDefault(Month.JAN),
                Name = "Styczeń",
                DateStart = DateTime.Parse("01/01/2024"),
                DateEnd = DateTime.Parse("31/01/2024")
            });

            Budgets.Add(new Budget
            {
                Id = SeedStaticValues.BudgetsGuid.GetValueOrDefault(Month.FEB),
                Name = "Luty",
                DateStart = DateTime.Parse("01/02/2024"),
                DateEnd = DateTime.Parse("29/02/2024")
            });

        }
    }
}
