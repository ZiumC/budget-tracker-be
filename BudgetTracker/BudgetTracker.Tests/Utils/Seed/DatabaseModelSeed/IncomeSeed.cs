using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed
{
    public class IncomeSeed
    {
        public enum Type { SURPLUS, PAYCHECK, SAVINGS }
        public readonly List<Income> Incomes = new List<Income>();

        public IncomeSeed() 
        {
            Incomes.Add(new Income 
            {
                Id = SeedStaticValues.IncomesGuid.GetValueOrDefault(Type.SURPLUS),
                Name = "Nadwyżka",
                Wage = 121.22m,
                DateUpdated = DateTime.Parse("29/12/2023"),
                IsSurplus = true,
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });

            Incomes.Add(new Income
            {
                Id = SeedStaticValues.IncomesGuid.GetValueOrDefault(Type.PAYCHECK),
                Name = "Wypłata",
                Wage = 2355,
                DateUpdated = DateTime.Parse("10/01/2024"),
                IsSurplus = false,
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });

            Incomes.Add(new Income
            {
                Id = SeedStaticValues.IncomesGuid.GetValueOrDefault(Type.SAVINGS),
                Name = "Oszczednosci",
                Wage = 2055,
                DateUpdated = DateTime.Parse("10/01/2024"),
                IsSurplus = false,
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });
        }
    }
}
