using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Tests.DbContexts
{
    public class TestContext
    {
        private async Task<MainDbContext> GetDatabaseContext()
        {
            var options = new DbContextOptionsBuilder<MainDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var databaseContext = new MainDbContext(options);
            databaseContext.Database.EnsureCreated();

            Guid janBudgetGuid = Guid.NewGuid();
            Guid febBudgetGuid = Guid.NewGuid();
            if (await databaseContext.Payment.CountAsync() <= 0)
            {
                databaseContext.Payment.Add(new Payment
                {
                    Id = Guid.NewGuid(),
                    Name = "Nelka",
                    Price = 180.00m,
                    Refund = 95.00m,
                    DateUpdated = DateTime.Parse("12/01/2024"),
                    IsPaid = false,
                    IdBudget = janBudgetGuid
                });

                databaseContext.Payment.Add(new Payment
                {
                    Id = Guid.NewGuid(),
                    Name = "Jedzenie",
                    Price = 210.00m,
                    Refund = 0.00m,
                    DateUpdated = DateTime.Parse("13/01/2024"),
                    IsPaid = true,
                    IdBudget = janBudgetGuid
                });
                await databaseContext.SaveChangesAsync();
            }

            if (await databaseContext.Income.CountAsync() <= 0)
            {
                databaseContext.Income.Add(new Income
                {
                    Id = Guid.NewGuid(),
                    Name = "Nadwyżka",
                    Wage = 121.22m,
                    DateUpdated = DateTime.Parse("29/12/2023"),
                    IsSurplus = true,
                    IdBudget = janBudgetGuid
                });

                databaseContext.Income.Add(new Income
                {
                    Id = Guid.NewGuid(),
                    Name = "Wypłata",
                    Wage = 2355,
                    DateUpdated = DateTime.Parse("10/01/2024"),
                    IsSurplus = false,
                    IdBudget = janBudgetGuid
                });

                databaseContext.Income.Add(new Income
                {
                    Id = Guid.NewGuid(),
                    Name = "Oszczednosci",
                    Wage = 2055,
                    DateUpdated = DateTime.Parse("10/01/2024"),
                    IsSurplus = false,
                    IdBudget = janBudgetGuid
                });

                await databaseContext.SaveChangesAsync();
            }

            if (await databaseContext.Budget.CountAsync() <= 0)
            {
                databaseContext.Budget.Add(new Budget
                {
                    Id = janBudgetGuid,
                    Name = "Styczeń",
                    DateStart = DateTime.Parse("01/01/2024"),
                    DateEnd = DateTime.Parse("31/01/2024")
                });

                databaseContext.Budget.Add(new Budget
                {
                    Id = febBudgetGuid,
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
