using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Tests.Utils;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Tests.DbContexts
{
    public class InMemoryContext
    {
        public async Task<MainDbContext> GetDatabaseContextAsync(bool isFuncitonal)
        {
            var dbName = !isFuncitonal ? Guid.NewGuid().ToString() : Dictionaries.DatabaseGuid.ToString();
            var options = new DbContextOptionsBuilder<MainDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var databaseContext = new MainDbContext(options);
            await databaseContext.Database.EnsureDeletedAsync();

            if (await databaseContext.Payment.CountAsync() <= 0)
            {
                databaseContext.Payment.Add(new Payment
                {
                    Id = Dictionaries.PaymentsGuid.GetValueOrDefault(Payments.FIRST),
                    Name = "Nelka",
                    Price = 180.00m,
                    Refund = 95.00m,
                    DateUpdated = DateTime.Parse("12/01/2024"),
                    IsPaid = false,
                    IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                });

                databaseContext.Payment.Add(new Payment
                {
                    Id = Dictionaries.PaymentsGuid.GetValueOrDefault(Payments.SECOND),
                    Name = "Jedzenie",
                    Price = 210.00m,
                    Refund = 0.00m,
                    DateUpdated = DateTime.Parse("13/01/2024"),
                    IsPaid = true,
                    IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                });
                await databaseContext.SaveChangesAsync();
            }

            if (await databaseContext.Income.CountAsync() <= 0)
            {
                databaseContext.Income.Add(new Income
                {
                    Id = Dictionaries.IncomesGuid.GetValueOrDefault(Incomes.SURPLUS),
                    Name = "Nadwyżka",
                    Wage = 121.22m,
                    DateUpdated = DateTime.Parse("29/12/2023"),
                    IsSurplus = true,
                    IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                });

                databaseContext.Income.Add(new Income
                {
                    Id = Dictionaries.IncomesGuid.GetValueOrDefault(Incomes.PAYCHECK),
                    Name = "Wypłata",
                    Wage = 2355,
                    DateUpdated = DateTime.Parse("10/01/2024"),
                    IsSurplus = false,
                    IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                });

                databaseContext.Income.Add(new Income
                {
                    Id = Dictionaries.IncomesGuid.GetValueOrDefault(Incomes.SAVINGS),
                    Name = "Oszczednosci",
                    Wage = 2055,
                    DateUpdated = DateTime.Parse("10/01/2024"),
                    IsSurplus = false,
                    IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                });

                await databaseContext.SaveChangesAsync();
            }

            if (await databaseContext.Budget.CountAsync() <= 0)
            {
                databaseContext.Budget.Add(new Budget
                {
                    Id = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN),
                    Name = "Styczeń",
                    DateStart = DateTime.Parse("01/01/2024"),
                    DateEnd = DateTime.Parse("31/01/2024")
                });

                databaseContext.Budget.Add(new Budget
                {
                    Id = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.FEB),
                    Name = "Luty",
                    DateStart = DateTime.Parse("01/02/2024"),
                    DateEnd = DateTime.Parse("29/02/2024")
                });

                await databaseContext.SaveChangesAsync();
            }

            return databaseContext;
        }
    }
}
